using System.Net;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>Spec: specs/001-export-csv.md, K5 and the HTTP shape of the response.</summary>
public sealed class ExportEndpointTests(DatabaseFixture database) : ApiTestBase(database)
{
    private static readonly Uri Url = new("/v1/users/export", UriKind.Relative);

    [Fact]
    public async Task Reader_is_forbidden()
    {
        var response = await ReaderClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_downloads_a_csv_file()
    {
        await SeedNumberedUsersAsync(2);

        var response = await AdminClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("text/csv");
        (await response.Content.ReadAsStringAsync(Ct)).ShouldStartWith("id,email,created_at\n");
    }
}
