using System.Net;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>Spec: specs/001-dostupnost-emailu.md, K6. Only the access rule needs HTTP, the rest is in unit tests.</summary>
public sealed class EmailAvailabilityEndpointTests(DatabaseFixture database) : ApiTestBase(database)
{
    private static readonly Uri Url = new("/v1/users/email-availability?email=anna%40example.test", UriKind.Relative);

    [Fact]
    public async Task Reader_is_forbidden()
    {
        var response = await ReaderClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_gets_200()
    {
        var response = await AdminClient().GetAsync(Url, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
