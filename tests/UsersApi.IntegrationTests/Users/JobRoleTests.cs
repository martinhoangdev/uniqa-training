using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

public sealed class JobRoleTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Creating_a_user_defaults_the_job_role_to_tester()
    {
        var response = await AdminClient().PostAsJsonAsync(
            "/v1/users",
            new { email = "new@example.test", name = "New User" },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await response.Content.ReadFromJsonAsync<UserDto>(Ct))!.JobRole.ShouldBe("tester");
    }

    [Fact]
    public async Task Changing_a_job_role_is_blocked_by_a_group_for_the_current_role_but_not_for_the_same_role()
    {
        var user = (await SeedUsersAsync(new User
        {
            Email = "tester@example.test",
            Name = "Tester",
            JobRole = "tester",
            CreatedAt = DateTimeOffset.UnixEpoch,
        }))[0];
        var groupResponse = await AdminClient().PostAsJsonAsync(
            "/v1/groups",
            new { name = "QA", jobRole = "tester" },
            Ct);
        groupResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var blocked = await AdminClient().PutAsJsonAsync(
            $"/v1/users/{user.Id}/job-role",
            new { jobRole = "developer" },
            Ct);
        blocked.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        blocked.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");

        var unchanged = await AdminClient().PutAsJsonAsync(
            $"/v1/users/{user.Id}/job-role",
            new { jobRole = " TESTER " },
            Ct);
        unchanged.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await unchanged.Content.ReadFromJsonAsync<UserDto>(Ct))!.JobRole.ShouldBe("tester");

        var stored = await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{user.Id}", Ct);
        stored!.JobRole.ShouldBe("tester");
    }

    [Fact]
    public async Task Changing_a_job_role_without_a_current_role_group_succeeds()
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
            new { jobRole = "developer" },
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<UserDto>(Ct))!.JobRole.ShouldBe("developer");
    }
}
