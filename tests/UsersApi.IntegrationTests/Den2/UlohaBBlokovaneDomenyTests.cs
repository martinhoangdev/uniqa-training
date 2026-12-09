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
/// Only one test checks the exact status code 400. The others check "not accepted and
/// nothing changed", so a single wrong status code does not hide which rule was missed.
/// </summary>
public sealed class UlohaBBlokovaneDomenyTests(DatabaseFixture database) : ApiTestBase(database)
{
    // PO: 400 with the error at the field email.
    [Fact]
    public async Task Blocked_domain_returns_400_naming_email()
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "eva@burner.test", name = "Eva" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain(f => IsField(f, "email"));
    }

    // Ticket and PO: subdomains are blocked, letter case does not matter.
    [Theory]
    [InlineData("eva@burner.test")]
    [InlineData("eva@BURNER.Test")]
    [InlineData("eva@mail.burner.test")]
    [InlineData("eva@trash-mail.test")]
    public async Task Create_with_blocked_domain_is_rejected_and_creates_nothing(string email)
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email, name = "Eva" }, Ct);

        response.IsSuccessStatusCode.ShouldBeFalse();
        (await TotalUsersAsync()).ShouldBe(0);
    }

    // Ticket: the list can change without a code change. PO: letter case in configuration does not matter.
    [Fact]
    public async Task Blocked_domains_come_from_configuration()
    {
        // A third item next to the two from appsettings.json, set as an environment variable, the way
        // a deployment changes configuration without a code change. Every way of reading configuration
        // in the API sees it. Index 2 does not compete with appsettings.json, arrays merge by index.
        // The variable is process-wide, other tests do not use spam.example.
        const string variable = "Users__BlockedEmailDomains__2";
        Environment.SetEnvironmentVariable(variable, "Spam.Example");
        try
        {
            await using var factory = new ApiFactory(Factory.ConnectionString);
            var admin = factory.CreateClientAs(TokenFactory.AdminRole);

            var blocked = await admin.PostAsJsonAsync("/v1/users", new { email = "a@spam.example", name = "A" }, Ct);
            var allowed = await admin.PostAsJsonAsync("/v1/users", new { email = "b@example.test", name = "B" }, Ct);

            blocked.IsSuccessStatusCode.ShouldBeFalse();
            allowed.StatusCode.ShouldBe(HttpStatusCode.Created);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }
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
    public async Task Update_to_blocked_domain_is_rejected_and_nothing_changes()
    {
        var anna = (await SeedUsersAsync(NewUser("anna@example.test")))[0];

        var response = await AdminClient().PutAsJsonAsync($"/v1/users/{anna.Id}", new { email = "anna@burner.test", name = "Anna" }, Ct);

        response.IsSuccessStatusCode.ShouldBeFalse();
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

        response.IsSuccessStatusCode.ShouldBeFalse();
        (await AdminClient().GetFromJsonAsync<UserDto>($"/v1/users/{old.Id}", Ct))!.Email.ShouldBe("old@burner.test");
    }

    private async Task<int> TotalUsersAsync() =>
        (await AdminClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct))!.TotalCount;

    private static bool IsField(string actual, string expected) =>
        string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);

    private static User NewUser(string email) =>
        new() { Email = email, Name = "Test User", CreatedAt = DateTimeOffset.UnixEpoch };
}
