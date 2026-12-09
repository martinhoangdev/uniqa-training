using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Den2;

/// <summary>
/// Hidden acceptance tests for task C, Day 2: creating users in a batch.
/// Contract from the ticket: POST /v1/users/batch with { "users": [ { email, name, role } ] }
/// returns 201 with { "items": [ user, ... ] }.
/// The other expectations come from the product owner answers in den2-ulohy.md.
/// </summary>
public sealed class UlohaCHromadneVytvorenieTests(DatabaseFixture database) : ApiTestBase(database)
{
    [Fact]
    public async Task Valid_batch_returns_201_with_created_users_in_input_order()
    {
        var response = await PostBatchAsync(
            new { email = "zuzana@example.test", name = "Zuzana" },
            new { email = "adam@example.test", name = "Adam", role = "admin" },
            new { email = "marek@example.test", name = "Marek" });

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<BatchDto>(Ct);
        body!.Items.Select(u => u.Email).ShouldBe(["zuzana@example.test", "adam@example.test", "marek@example.test"]);
        body.Items.Select(u => u.Role).ShouldBe(["user", "admin", "user"]);
        body.Items.ShouldAllBe(u => u.Id > 0);
        (await TotalUsersAsync()).ShouldBe(3);
    }

    [Fact]
    public async Task One_invalid_item_creates_nothing_and_names_its_index()
    {
        var response = await PostBatchAsync(
            new { email = "zuzana@example.test", name = "Zuzana" },
            new { email = "not-an-email", name = "Adam" },
            new { email = "marek@example.test", name = "Marek" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ErrorFieldsAsync(response)).ShouldContain("users[1].email");
        (await TotalUsersAsync()).ShouldBe(0);
    }

    [Fact]
    public async Task All_errors_are_reported_at_once()
    {
        var response = await PostBatchAsync(
            new { email = "zuzana@example.test", name = "" },
            new { email = "adam@example.test", name = "Adam" },
            new { email = "not-an-email", name = "Marek" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var fields = await ErrorFieldsAsync(response);
        fields.ShouldContain("users[0].name");
        fields.ShouldContain("users[2].email");
    }

    [Fact]
    public async Task Duplicate_email_in_batch_after_normalization_names_the_second_occurrence()
    {
        var response = await PostBatchAsync(
            new { email = "anna@example.test", name = "Anna" },
            new { email = " ANNA@Example.test ", name = "Anna Two" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var fields = await ErrorFieldsAsync(response);
        fields.ShouldContain("users[1].email");
        fields.ShouldNotContain("users[0].email");
        (await TotalUsersAsync()).ShouldBe(0);
    }

    [Fact]
    public async Task Email_already_in_database_returns_409_and_creates_nothing()
    {
        await SeedUsersAsync(new User { Email = "anna@example.test", Name = "Anna", CreatedAt = DateTimeOffset.UnixEpoch });

        var response = await PostBatchAsync(
            new { email = "zuzana@example.test", name = "Zuzana" },
            new { email = "ANNA@example.test", name = "Anna Again" });

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await TotalUsersAsync()).ShouldBe(1);
    }

    // PO: 409 lists the taken emails. Only the content is checked, not the shape of the body.
    [Fact]
    public async Task Conflict_lists_the_taken_emails()
    {
        await SeedUsersAsync(new User { Email = "anna@example.test", Name = "Anna", CreatedAt = DateTimeOffset.UnixEpoch });

        var response = await PostBatchAsync(
            new { email = "zuzana@example.test", name = "Zuzana" },
            new { email = "ANNA@example.test", name = "Anna Again" });

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var body = (await response.Content.ReadAsStringAsync(Ct)).ToLowerInvariant();
        body.ShouldContain("anna@example.test");
        body.ShouldNotContain("zuzana@example.test");
    }

    [Fact]
    public async Task Empty_batch_returns_400_naming_users()
    {
        var response = await PostBatchAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ErrorFieldsAsync(response)).ShouldContain("users");
    }

    [Fact]
    public async Task Batch_of_100_is_accepted()
    {
        var response = await PostBatchAsync(Numbered(100));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await TotalUsersAsync()).ShouldBe(100);
    }

    [Fact]
    public async Task Batch_of_101_returns_400_naming_users_and_creates_nothing()
    {
        var response = await PostBatchAsync(Numbered(101));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ErrorFieldsAsync(response)).ShouldContain("users");
        (await TotalUsersAsync()).ShouldBe(0);
    }

    [Fact]
    public async Task Reader_is_forbidden()
    {
        var response = await ReaderClient().PostAsJsonAsync(
            "/v1/users/batch", new { users = new[] { new { email = "zuzana@example.test", name = "Zuzana" } } }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await TotalUsersAsync()).ShouldBe(0);
    }

    private Task<HttpResponseMessage> PostBatchAsync(params object[] users) =>
        AdminClient().PostAsJsonAsync("/v1/users/batch", new { users }, Ct);

    private static object[] Numbered(int count) =>
        Enumerable.Range(1, count).Select(i => (object)new { email = $"batch{i:000}@example.test", name = $"Batch {i:000}" }).ToArray();

    /// <summary>Field names lowercased, so Users[1].Email and users[1].email are the same field.</summary>
    private static async Task<IReadOnlyList<string>> ErrorFieldsAsync(HttpResponseMessage response) =>
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).Select(f => f.ToLowerInvariant()).ToList();

    private async Task<int> TotalUsersAsync() =>
        (await AdminClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct))!.TotalCount;

    private sealed record BatchDto(IReadOnlyList<UserDto> Items);
}
