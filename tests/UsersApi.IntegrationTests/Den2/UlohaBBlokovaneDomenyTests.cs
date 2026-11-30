using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Den2;

/// <summary>
/// Hidden acceptance tests for task B, Day 2: blocked email domains.
/// Contract from the ticket: the list is in configuration Users:BlockedEmailDomains,
/// appsettings.json starts with burner.test and trash-mail.test.
/// The other expectations come from the product owner answers in den2-ulohy.md.
/// </summary>
public sealed class UlohaBBlokovaneDomenyTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Theory]
    [InlineData("eva@burner.test")]
    [InlineData("eva@BURNER.Test")]
    [InlineData("eva@mail.burner.test")]
    [InlineData("eva@trash-mail.test")]
    public async Task Create_with_blocked_domain_returns_400_naming_email_and_creates_nothing(string email)
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email, name = "Eva" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain(f => IsField(f, "email"));
        (await TotalUsersAsync()).ShouldBe(0);
    }

    [Theory]
    [InlineData("eva@notburner.test")]
    [InlineData("eva@burner.test.example.test")]
    public async Task Domain_that_only_resembles_a_blocked_one_is_allowed(string email)
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email, name = "Eva" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Update_to_blocked_domain_returns_400_and_nothing_changes()
    {
        var anna = (await SeedUsersAsync(NewUser("anna@example.test")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{anna.Id}", new { email = "anna@burner.test", name = "Anna" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{anna.Id}", Ct))!.Email.ShouldBe("anna@example.test");
    }

    [Fact]
    public async Task Existing_user_with_blocked_domain_can_rename_without_changing_email()
    {
        var old = (await SeedUsersAsync(NewUser("old@burner.test")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{old.Id}", new { email = "old@burner.test", name = "Renamed" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<UserDto>(Ct))!.Name.ShouldBe("Renamed");
    }

    [Fact]
    public async Task Same_blocked_email_in_other_case_is_not_a_change()
    {
        var old = (await SeedUsersAsync(NewUser("old@burner.test")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{old.Id}", new { email = " OLD@Burner.test ", name = "Renamed" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Existing_user_with_blocked_domain_cannot_move_to_another_blocked_domain()
    {
        var old = (await SeedUsersAsync(NewUser("old@burner.test")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{old.Id}", new { email = "old@trash-mail.test", name = "Old" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    private async Task<int> TotalUsersAsync() =>
        (await AdminClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct))!.TotalCount;

    private static bool IsField(string actual, string expected) =>
        string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);

    private static User NewUser(string email) =>
        new() { Email = email, Name = "Test User", CreatedAt = DateTimeOffset.UnixEpoch };
}
