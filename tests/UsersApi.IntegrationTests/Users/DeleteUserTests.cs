using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>An administrator deletes users.</summary>
public sealed class DeleteUserTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Fact]
    public async Task Delete_returns_204_and_user_is_gone_from_detail_and_list()
    {
        var users = await SeedUsersAsync(NewUser("anna@example.test"), NewUser("peter@example.test"));

        var response = await AdminClient().DeleteAsync(new Uri($"/v1/users/{users[0].Id}", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await AdminClient().GetAsync(new Uri($"/v1/users/{users[0].Id}", UriKind.Relative), Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var page = await AdminClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct);
        page!.Items.Select(u => u.Id).ShouldBe([users[1].Id]);
    }

    [Fact]
    public async Task Unknown_id_returns_404()
    {
        var response = await AdminClient().DeleteAsync(new Uri("/v1/users/999999", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Deleting_the_last_admin_is_allowed()
    {
        var admin = (await SeedUsersAsync(NewUser("only.admin@example.test", UserRole.Admin)))[0];

        var response = await AdminClient().DeleteAsync(new Uri($"/v1/users/{admin.Id}", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    private static User NewUser(string email, UserRole role = UserRole.User) =>
        new() { Email = email, Name = email, Role = role, CreatedAt = DateTimeOffset.UnixEpoch };
}
