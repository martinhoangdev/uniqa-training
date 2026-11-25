using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>A reader opens the detail of a single user.</summary>
public sealed class GetUserTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Fact]
    public async Task Existing_id_returns_all_user_fields()
    {
        var createdAt = new DateTimeOffset(2026, 3, 4, 10, 30, 0, TimeSpan.Zero);
        var seeded = await SeedUsersAsync(new User
        {
            Email = "anna.novak@example.test",
            Name = "Anna Novak",
            Role = UserRole.Admin,
            CreatedAt = createdAt,
        });

        var response = await ReaderClient().GetAsync(new Uri($"/v1/users/{seeded[0].Id}", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var user = await response.Content.ReadFromJsonAsync<UserDto>(Ct);
        user.ShouldBe(new UserDto(seeded[0].Id, "anna.novak@example.test", "Anna Novak", "admin", createdAt));
    }

    [Fact]
    public async Task Unknown_id_returns_404_problem_details()
    {
        var response = await ReaderClient().GetAsync(new Uri("/v1/users/999999", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }
}
