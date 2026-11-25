using System.Net;
using System.Net.Http.Json;
using System.Text;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>An administrator creates users.</summary>
public sealed class CreateUserTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Fact]
    public async Task Valid_create_returns_201_with_location_and_default_role_user()
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "eva.kral@example.test", name = "Eva Kral" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<UserDto>(Ct);
        created.ShouldNotBeNull();
        created.Role.ShouldBe("user");
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.AbsolutePath.ShouldBe($"/v1/users/{created.Id}");

        var fetched = await AdminClient().GetFromJsonAsync<UserDto>(response.Headers.Location, Ct);
        fetched.ShouldBe(created);
    }

    [Fact]
    public async Task Explicit_admin_role_is_respected()
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "boss@example.test", name = "Boss", role = "admin" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await response.Content.ReadFromJsonAsync<UserDto>(Ct))!.Role.ShouldBe("admin");
    }

    [Fact]
    public async Task Duplicate_email_in_different_case_returns_409()
    {
        await SeedUsersAsync(new User { Email = "anna@example.test", Name = "Anna", CreatedAt = DateTimeOffset.UnixEpoch });

        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "ANNA@Example.test", name = "Anna Two" }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }

    [Theory]
    [InlineData("""{"email":"a@example.test"}""", "name")]
    [InlineData("""{"email":"a@example.test","name":""}""", "name")]
    [InlineData("""{"email":"a@example.test","name":"   "}""", "name")]
    [InlineData("""{"email":"not-an-email","name":"Eva"}""", "email")]
    [InlineData("""{"name":"Eva"}""", "email")]
    public async Task Invalid_input_returns_400_naming_the_field(string body, string field)
    {
        var response = await PostRawAsync(body);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain(field);
    }

    [Fact]
    public async Task Name_longer_than_100_characters_returns_400()
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "long@example.test", name = new string('x', 101) }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain("name");
    }

    [Fact]
    public async Task Whitespace_is_trimmed_and_email_lowercased()
    {
        var response = await AdminClient().PostAsJsonAsync("/v1/users", new { email = "  Eva.Kral@Example.TEST ", name = "  Eva Kral " }, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<UserDto>(Ct);
        created!.Email.ShouldBe("eva.kral@example.test");
        created.Name.ShouldBe("Eva Kral");
    }

    [Fact]
    public async Task Malformed_json_returns_400()
    {
        var response = await PostRawAsync("""{"email": "a@example.test", "name": """);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Unknown_fields_are_ignored()
    {
        var response = await PostRawAsync("""{"email":"extra@example.test","name":"Extra","favouriteColour":"lime"}""");

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    private Task<HttpResponseMessage> PostRawAsync(string json) =>
        AdminClient().PostAsync(
            new Uri("/v1/users", UriKind.Relative),
            new StringContent(json, Encoding.UTF8, "application/json"),
            Ct);
}
