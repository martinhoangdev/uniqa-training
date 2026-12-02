using System.Net;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>Spec: specs/001-export-csv.md.</summary>
public sealed class ExportUsersTests(DatabaseFixture database) : ApiTestBase(database)
{
    private static readonly Uri Url = new("/v1/users/export", UriKind.Relative);

    [Fact]
    public async Task Export_as_reader_returns_403()
    {
        // K5
        var response = await ReaderClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Export_has_header_and_one_row_per_user()
    {
        // K1, K2, K3
        await SeedNumberedUsersAsync(2);

        var response = await AdminClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("text/csv");
        var lines = (await response.Content.ReadAsStringAsync(Ct)).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        lines[0].ShouldBe("id,email,created_at");
        lines[1].ShouldEndWith(",user01@example.test,2026-01-01T08:00:00Z");
        lines.Length.ShouldBe(3);
    }

    [Fact]
    public async Task Empty_export_has_only_the_header()
    {
        // K4
        var response = await AdminClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(Ct)).Trim().ShouldBe("id,email,created_at");
    }
}
