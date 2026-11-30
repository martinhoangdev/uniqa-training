using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

public sealed class JobRoleValidationTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Unsupported_job_role_is_rejected_without_changing_user()
    {
        var user = (await SeedUsersAsync(new User
        {
            Email = "tester@example.test",
            Name = "Tester",
            JobRole = "tester",
            CreatedAt = DateTimeOffset.UnixEpoch,
        }))[0];

        var response = await AdminClient().PutAsJsonAsync(
            $"/v1/users/{user.Id}/job-role",
            new { jobRole = "analyst" },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var stored = await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{user.Id}", Ct);
        stored!.JobRole.ShouldBe("tester");
    }

    [Fact]
    public async Task Supported_job_role_is_normalized_to_its_canonical_value()
    {
        var response = await AdminClient().PostAsJsonAsync(
            "/v1/users",
            new { email = "devops@example.test", name = "DevOps", jobRole = " DEVOPS " },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await response.Content.ReadFromJsonAsync<UserDto>(Ct))!.JobRole.ShouldBe("devOps");
    }
}
