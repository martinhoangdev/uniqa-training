using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>Spec: specs/001-blokovane-domeny.md. Checks only that the list from appsettings.json reaches the service.</summary>
public sealed class BlockedEmailDomainEndpointTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Domain_from_appsettings_is_blocked()
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "eva@burner.test", name = "Eva" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain("email");
    }
}
