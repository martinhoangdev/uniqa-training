using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests;

/// <summary>Anonymous health check of the service and its database.</summary>
public sealed class HealthTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Healthy_service_and_database_return_200_without_token()
    {
        var response = await Factory.CreateClientWithToken(null).GetAsync(new Uri("/health", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        body.GetProperty("status").GetString().ShouldBe("Healthy");
        body.GetProperty("entries").GetProperty("database").GetProperty("status").GetString().ShouldBe("Healthy");
    }

    [Fact]
    public async Task Unreachable_database_returns_503_naming_the_database()
    {
        // Read-only mode does not create a missing file, so the database cannot be opened.
        var missingFile = Path.Combine(Path.GetTempPath(), $"usersapi-missing-{Guid.NewGuid():N}.db");
        await using var factory = new ApiFactory($"Data Source={missingFile};Mode=ReadOnly");

        var response = await factory.CreateClient().GetAsync(new Uri("/health", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        body.GetProperty("status").GetString().ShouldBe("Unhealthy");
        body.GetProperty("entries").GetProperty("database").GetProperty("status").GetString().ShouldBe("Unhealthy");
    }
}
