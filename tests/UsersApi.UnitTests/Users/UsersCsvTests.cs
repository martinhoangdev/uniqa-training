using System.Globalization;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Spec: specs/001-export-csv.md. CSV format, without HTTP.</summary>
public sealed class UsersCsvTests
{
    [Fact]
    public void Csv_starts_with_header_and_has_a_row_per_user()
    {
        // K1, K2
        var csv = UsersCsv.Write([User(7, "anna@example.test", new DateTimeOffset(2026, 11, 19, 12, 0, 0, TimeSpan.Zero))]);

        Lines(csv).ShouldBe(["id,email,created_at", "7,anna@example.test,2026-11-19T12:00:00Z"]);
    }

    [Fact]
    public void Created_at_is_utc_iso_8601_in_any_culture()
    {
        // K3: a Slovak Windows formats dates differently than the build server.
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("sk-SK");
        try
        {
            var csv = UsersCsv.Write([User(1, "anna@example.test", new DateTimeOffset(2026, 11, 19, 13, 0, 0, TimeSpan.FromHours(1)))]);

            Lines(csv)[1].ShouldBe("1,anna@example.test,2026-11-19T12:00:00Z");
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void Empty_list_gives_only_the_header()
    {
        // K4
        Lines(UsersCsv.Write([])).ShouldBe(["id,email,created_at"]);
    }

    private static string[] Lines(string csv) => csv.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    private static User User(int id, string email, DateTimeOffset createdAt) =>
        new() { Id = id, Email = email, Name = "Test", CreatedAt = createdAt };
}

/// <summary>Spec: specs/001-export-csv.md, the row limit.</summary>
public sealed class ExportTests
{
    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public ExportTests()
    {
        _service = new UserService(_repository, TimeProvider.System, NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Exactly_50000_users_are_exported()
    {
        AddUsers(UserService.MaxExportRows);

        var result = await _service.ExportAsync(Ct);

        result.Value.ShouldNotBeNull().Count.ShouldBe(50_000);
    }

    [Fact]
    public async Task More_than_50000_users_is_invalid()
    {
        AddUsers(UserService.MaxExportRows + 1);

        var result = await _service.ExportAsync(Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
    }

    private void AddUsers(int count)
    {
        for (var i = 1; i <= count; i++)
        {
            _repository.Add($"user{i}@example.test", $"User {i}");
        }
    }
}
