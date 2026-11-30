using System.Net;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Den2;

/// <summary>
/// Hidden acceptance tests for the fallback task, Day 2: CSV export.
/// Written only from the finished spec in den2-priklady.md, example 1. The spec says nothing
/// about the order of rows, so the tests do not check it.
/// </summary>
public sealed class ExportCsvTests(DatabaseFixture database) : ApiTestBase(database)
{
    private const string Header = "id,email,created_at";
    private static readonly Uri ExportUrl = new("/v1/users/export", UriKind.Relative);

    [Fact]
    public async Task Admin_gets_csv_with_header_and_one_row_per_user()
    {
        var at = new DateTimeOffset(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);
        var users = await SeedUsersAsync(NewUser("anna@example.test", at), NewUser("peter@example.test", at));

        var response = await AdminClient().GetAsync(ExportUrl, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("text/csv");
        var lines = await ReadLinesAsync(response);
        lines[0].ShouldBe(Header);
        lines.Skip(1).ShouldBe(
            [
                $"{users[0].Id},anna@example.test,2026-11-19T12:00:00Z",
                $"{users[1].Id},peter@example.test,2026-11-19T12:00:00Z",
            ],
            ignoreOrder: true);
    }

    [Fact]
    public async Task Created_at_stored_with_offset_is_exported_in_utc()
    {
        var users = await SeedUsersAsync(NewUser("anna@example.test", new DateTimeOffset(2026, 11, 19, 13, 0, 0, TimeSpan.FromHours(1))));

        var lines = await ReadLinesAsync(await AdminClient().GetAsync(ExportUrl, Ct));

        lines[1].ShouldBe($"{users[0].Id},anna@example.test,2026-11-19T12:00:00Z");
    }

    [Fact]
    public async Task Empty_database_returns_only_the_header()
    {
        var response = await AdminClient().GetAsync(ExportUrl, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await ReadLinesAsync(response)).ShouldBe([Header]);
    }

    [Fact]
    public async Task Reader_is_forbidden()
    {
        var response = await ReaderClient().GetAsync(ExportUrl, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task More_than_50000_users_returns_400_with_problem_details()
    {
        // One SQLite INSERT with a recursive CTE; 50 001 rows through EF Core would be slow.
        // CreatedAt is stored as UTC ticks, see AppDbContext.
        var createdAt = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero).UtcTicks;
        await WithDbAsync(db => db.Database.ExecuteSqlAsync(
            $"""
            WITH RECURSIVE n(value) AS (SELECT 1 UNION ALL SELECT value + 1 FROM n WHERE value < 50001)
            INSERT INTO Users (Email, Name, Role, CreatedAt)
            SELECT 'bulk' || value || '@example.test', 'Bulk ' || value, 'User', {createdAt}
            FROM n
            """,
            Ct));

        var response = await AdminClient().GetAsync(ExportUrl, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }

    private static async Task<IReadOnlyList<string>> ReadLinesAsync(HttpResponseMessage response) =>
        (await response.Content.ReadAsStringAsync(Ct))
            .Split('\n')
            .Select(line => line.TrimEnd('\r'))
            .Where(line => line.Length > 0)
            .ToList();

    private static User NewUser(string email, DateTimeOffset createdAt) =>
        new() { Email = email, Name = "Test User", CreatedAt = createdAt };
}
