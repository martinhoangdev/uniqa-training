using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Groups;

public sealed class GroupsApiTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Group_members_are_users_with_the_same_job_role()
    {
        await SeedUsersAsync(
            NewUser("tester1@example.test", "Tester 1", "tester"),
            NewUser("tester2@example.test", "Tester 2", "tester"),
            NewUser("developer@example.test", "Developer", "developer"));

        var created = await AdminClient().PostAsJsonAsync(
            "/v1/groups",
            new { name = "QA", jobRole = " TESTER " },
            Ct);
        created.StatusCode.ShouldBe(HttpStatusCode.Created);
        var group = (await created.Content.ReadFromJsonAsync<GroupDto>(Ct))!;
        group.JobRole.ShouldBe("tester");

        var members = await ReaderClient().GetFromJsonAsync<UserPageDto>(
            $"/v1/groups/{group.Id}/members",
            Ct);

        members!.TotalCount.ShouldBe(2);
        members.Items.Select(user => user.Email).ShouldBe(["tester1@example.test", "tester2@example.test"]);

        var userGroups = await ReaderClient().GetFromJsonAsync<GroupPageDto>(
            $"/v1/users/{members.Items[0].Id}/groups",
            Ct);
        userGroups!.Items.ShouldContain(group);
    }

    [Fact]
    public async Task Group_names_are_not_required_to_be_unique_or_limited_to_a_new_length()
    {
        var longName = new string('g', 300);
        var first = await AdminClient().PostAsJsonAsync(
            "/v1/groups",
            new { name = longName, jobRole = "tester" },
            Ct);
        var second = await AdminClient().PostAsJsonAsync(
            "/v1/groups",
            new { name = longName, jobRole = "tester" },
            Ct);

        first.StatusCode.ShouldBe(HttpStatusCode.Created);
        second.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await AdminClient().GetFromJsonAsync<GroupPageDto>("/v1/groups", Ct))!.TotalCount.ShouldBe(2);
    }

    [Fact]
    public async Task Reader_can_read_groups_but_cannot_write_them()
    {
        var response = await ReaderClient().GetAsync("/v1/groups", Ct);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var denied = await ReaderClient().PostAsJsonAsync(
            "/v1/groups",
            new { name = "QA", jobRole = "tester" },
            Ct);
        denied.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static User NewUser(string email, string name, string jobRole) =>
        new() { Email = email, Name = name, JobRole = jobRole, CreatedAt = DateTimeOffset.UnixEpoch };
}
