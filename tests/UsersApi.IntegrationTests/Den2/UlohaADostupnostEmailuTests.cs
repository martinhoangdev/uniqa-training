using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Den2;

/// <summary>
/// Hidden acceptance tests for task A, Day 2: email availability.
/// Contract from the ticket: GET /v1/users/email-availability?email=...&amp;excludeId=...
/// returns { "email": "...", "available": true|false }.
/// The other expectations come from the product owner answers in den2-ulohy.md.
/// </summary>
public sealed class UlohaADostupnostEmailuTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Unused_email_is_available_and_returned_normalized()
    {
        var response = await AdminClient().GetAsync(Url(" New.Person@Example.TEST "), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AvailabilityDto>(Ct);
        body.ShouldBe(new AvailabilityDto("new.person@example.test", Available: true));
    }

    [Fact]
    public async Task Email_of_existing_user_in_other_case_is_not_available()
    {
        await SeedUsersAsync(NewUser("anna@example.test"));

        var body = await AdminClient().GetFromJsonAsync<AvailabilityDto>(Url("ANNA@Example.test"), Ct);

        body.ShouldBe(new AvailabilityDto("anna@example.test", Available: false));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("two@@example.test")]
    public async Task Invalid_email_returns_400_naming_email(string email)
    {
        var response = await AdminClient().GetAsync(Url(email), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain(f => IsField(f, "email"));
    }

    [Fact]
    public async Task Missing_email_returns_400_naming_email()
    {
        var response = await AdminClient().GetAsync(new Uri("/v1/users/email-availability", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain(f => IsField(f, "email"));
    }

    [Fact]
    public async Task Reader_is_forbidden()
    {
        var response = await ReaderClient().GetAsync(Url("anna@example.test"), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Own_email_is_available_when_the_user_is_excluded()
    {
        var anna = (await SeedUsersAsync(NewUser("anna@example.test")))[0];

        var body = await AdminClient().GetFromJsonAsync<AvailabilityDto>(Url("anna@example.test", anna.Id), Ct);

        body!.Available.ShouldBeTrue();
    }

    [Fact]
    public async Task Email_of_another_user_is_not_available_even_with_exclusion()
    {
        var users = await SeedUsersAsync(NewUser("anna@example.test"), NewUser("peter@example.test"));

        var body = await AdminClient().GetFromJsonAsync<AvailabilityDto>(Url("anna@example.test", users[1].Id), Ct);

        body!.Available.ShouldBeFalse();
    }

    [Fact]
    public async Task Unknown_excluded_user_returns_404()
    {
        // A missing route also returns 404 with problem details, so first prove the endpoint exists.
        (await AdminClient().GetAsync(Url("anna@example.test"), Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);

        var response = await AdminClient().GetAsync(Url("anna@example.test", excludeId: 999999), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private static Uri Url(string email, int? excludeId = null) =>
        new($"/v1/users/email-availability?email={Uri.EscapeDataString(email)}"
            + (excludeId is null ? string.Empty : $"&excludeId={excludeId}"), UriKind.Relative);

    private static bool IsField(string actual, string expected) =>
        string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);

    private static User NewUser(string email) =>
        new() { Email = email, Name = "Test User", CreatedAt = DateTimeOffset.UnixEpoch };

    private sealed record AvailabilityDto(string Email, bool Available);
}
