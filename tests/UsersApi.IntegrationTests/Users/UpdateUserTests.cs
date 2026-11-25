using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>An administrator updates name and email.</summary>
public sealed class UpdateUserTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Fact]
    public async Task Valid_update_returns_200_and_stores_the_change()
    {
        var anna = (await SeedUsersAsync(NewUser("anna@example.test", "Anna")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{anna.Id}", new { email = "anna.new@example.test", name = "Anna New" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var stored = await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{anna.Id}", Ct);
        stored!.Email.ShouldBe("anna.new@example.test");
        stored.Name.ShouldBe("Anna New");
    }

    [Fact]
    public async Task Email_of_another_user_returns_409_and_nothing_changes()
    {
        var users = await SeedUsersAsync(NewUser("anna@example.test", "Anna"), NewUser("peter@example.test", "Peter"));

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{users[1].Id}", new { email = "anna@example.test", name = "Peter Changed" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var peter = await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{users[1].Id}", Ct);
        peter!.Email.ShouldBe("peter@example.test");
        peter.Name.ShouldBe("Peter");
    }

    [Fact]
    public async Task Unknown_id_returns_404()
    {
        var response = await AdminClient().PutAsJsonAsync("/v1/users/999999", new { email = "x@example.test", name = "X" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Role_in_body_is_ignored()
    {
        var anna = (await SeedUsersAsync(NewUser("anna@example.test", "Anna")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{anna.Id}", new { email = "anna@example.test", name = "Anna", role = "admin" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<UserDto>(Ct))!.Role.ShouldBe("user");
    }

    private static User NewUser(string email, string name) =>
        new() { Email = email, Name = name, CreatedAt = DateTimeOffset.UnixEpoch };
}
