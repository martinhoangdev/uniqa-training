using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>Spec: specs/001-hromadne-vytvorenie.md. HTTP-only parts: access, binding and the transaction.</summary>
public sealed class CreateBatchEndpointTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Reader_is_forbidden()
    {
        // K7
        var response = await ReaderClient().PostAsJsonAsync(
            "/v1/users/batch", new { users = new[] { new { email = "zuzana@example.test", name = "Zuzana" } } }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Missing_users_names_the_field()
    {
        // K6
        var response = await AdminClient().PostAsJsonAsync("/v1/users/batch", new { }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain("users");
    }

    [Fact]
    public async Task Valid_batch_is_stored()
    {
        // K1
        var response = await AdminClient().PostAsJsonAsync(
            "/v1/users/batch",
            new { users = new[] { new { email = "zuzana@example.test", name = "Zuzana" }, new { email = "adam@example.test", name = "Adam" } } },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await AdminClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct))!.TotalCount.ShouldBe(2);
    }
}
