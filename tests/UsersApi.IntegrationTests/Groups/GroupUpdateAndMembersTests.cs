using System.Net;
using System.Net.Http.Json;
using System.Text;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Groups;

public sealed class GroupUpdateAndMembersTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Theory]
    [InlineData("{\"jobRole\":\"tester\"}")]
    [InlineData("{\"name\":null,\"jobRole\":\"tester\"}")]
    [InlineData("{\"name\":\"QA\",\"jobRole\":null}")]
    [InlineData("{\"name\":\" \",\"jobRole\":\"tester\"}")]
    [InlineData("{\"name\":\"QA\",\"jobRole\":\" \"}")]
    [InlineData("{\"name\":\"QA\",\"jobRole\":\"analyst\"}")]
    public async Task Invalid_group_update_does_not_change_the_group(string body)
    {
        var group = await CreateGroupAsync("QA", "tester");

        var response = await AdminClient().PutAsync(
            $"/v1/groups/{group.Id}",
            new StringContent(body, Encoding.UTF8, "application/json"),
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var stored = await AdminClient().GetFromJsonAsync<GroupDto>($"/v1/groups/{group.Id}", Ct);
        stored.ShouldBe(group);
    }

    [Fact]
    public async Task Group_updates_replace_members_by_job_role_and_users_endpoint_is_paginated()
    {
        var users = await SeedUsersAsync(
            NewUser("tester1@example.test", "Tester 1", "tester"),
            NewUser("tester2@example.test", "Tester 2", "tester"),
            NewUser("developer@example.test", "Developer", "developer"));
        var group = await CreateGroupAsync("QA", "tester");

        var rename = await AdminClient().PutAsJsonAsync(
            $"/v1/groups/{group.Id}",
            new { name = "Quality Assurance", jobRole = "tester" },
            Ct);
        rename.StatusCode.ShouldBe(HttpStatusCode.OK);
        var renamed = (await rename.Content.ReadFromJsonAsync<GroupDto>(Ct))!;
        renamed.Name.ShouldBe("Quality Assurance");
        renamed.JobRole.ShouldBe("tester");

        var testers = await ReaderClient().GetFromJsonAsync<UserPageDto>(
            $"/v1/groups/{group.Id}/users?page=1&pageSize=1",
            Ct);
        testers!.TotalCount.ShouldBe(2);
        testers.Items.Count.ShouldBe(1);

        var roleChange = await AdminClient().PutAsJsonAsync(
            $"/v1/groups/{group.Id}",
            new { name = "Development", jobRole = "developer" },
            Ct);
        roleChange.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await roleChange.Content.ReadFromJsonAsync<GroupDto>(Ct))!
            .ShouldBe(new GroupDto(group.Id, "Development", "developer"));

        var developers = await ReaderClient().GetFromJsonAsync<UserPageDto>(
            $"/v1/groups/{group.Id}/users",
            Ct);
        developers!.TotalCount.ShouldBe(1);
        developers.Items.Single().Email.ShouldBe("developer@example.test");
        developers.Items.Single().JobRole.ShouldBe("developer");
        var tester1 = await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{users[0].Id}", Ct);
        var tester2 = await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{users[1].Id}", Ct);
        tester1!.JobRole.ShouldBe("tester");
        tester2!.JobRole.ShouldBe("tester");
    }

    [Fact]
    public async Task Deleting_a_group_preserves_users_and_allows_their_job_role_to_change()
    {
        var user = (await SeedUsersAsync(
            NewUser("tester@example.test", "Tester", "tester")))[0];
        var group = await CreateGroupAsync("QA", "tester");

        var blocked = await AdminClient().PutAsJsonAsync(
            $"/v1/users/{user.Id}/job-role",
            new { jobRole = "developer" },
            Ct);
        blocked.StatusCode.ShouldBe(HttpStatusCode.Conflict);

        var deleted = await AdminClient().DeleteAsync($"/v1/groups/{group.Id}", Ct);
        deleted.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var existingUser = await AdminClient().GetAsync($"/v1/users/{user.Id}", Ct);
        existingUser.StatusCode.ShouldBe(HttpStatusCode.OK);
        var changed = await AdminClient().PutAsJsonAsync(
            $"/v1/users/{user.Id}/job-role",
            new { jobRole = "developer" },
            Ct);
        changed.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private async Task<GroupDto> CreateGroupAsync(string name, string jobRole)
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/groups", new { name, jobRole }, Ct);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<GroupDto>(Ct))!;
    }

    private static User NewUser(string email, string name, string jobRole) =>
        new() { Email = email, Name = name, JobRole = jobRole, CreatedAt = DateTimeOffset.UnixEpoch };
}
