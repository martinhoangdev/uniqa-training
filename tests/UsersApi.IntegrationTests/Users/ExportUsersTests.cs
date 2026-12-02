using System.Net;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>Spec: specs/001-export-csv.md.</summary>
public sealed class ExportUsersTests(DatabaseFixture database) : ApiTestBase(database)
{
    private static readonly Uri Url = new("/v1/users/export", UriKind.Relative);

    [Fact]
    public async Task Export_works()
    {
        await SeedNumberedUsersAsync(2);

        var response = await AdminClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("text/csv");
    }

    [Fact]
    public async Task Empty_export_works()
    {
        var response = await AdminClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
