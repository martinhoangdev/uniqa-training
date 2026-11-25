using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Auth;

/// <summary>Readers only read, admins also write, unknown roles get nothing.</summary>
public sealed class AuthorizationTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Theory]
    [MemberData(nameof(Endpoints.WriteData), MemberType = typeof(Endpoints))]
    public async Task Reader_cannot_write_and_nothing_changes(string endpoint)
    {
        var user = (await SeedNumberedUsersAsync(1))[0];

        var response = await Endpoints.CallAsync(ReaderClient(), endpoint, user.Id, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        var page = await AdminClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct);
        page!.Items.ShouldHaveSingleItem().Email.ShouldBe(user.Email);
    }

    [Theory]
    [InlineData(Endpoints.List)]
    [InlineData(Endpoints.Get)]
    public async Task Reader_can_read(string endpoint)
    {
        var user = (await SeedNumberedUsersAsync(1))[0];

        var response = await Endpoints.CallAsync(ReaderClient(), endpoint, user.Id, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [MemberData(nameof(Endpoints.AllData), MemberType = typeof(Endpoints))]
    public async Task Admin_is_allowed_everywhere(string endpoint)
    {
        var user = (await SeedNumberedUsersAsync(1))[0];

        var response = await Endpoints.CallAsync(AdminClient(), endpoint, user.Id, Ct);

        response.IsSuccessStatusCode.ShouldBeTrue($"{endpoint} returned {(int)response.StatusCode}");
    }

    [Theory]
    [MemberData(nameof(Endpoints.AllData), MemberType = typeof(Endpoints))]
    public async Task Token_without_a_known_role_is_forbidden(string endpoint)
    {
        var user = (await SeedNumberedUsersAsync(1))[0];
        var client = Factory.CreateClientWithToken(TokenFactory.Create("guest"));

        var response = await Endpoints.CallAsync(client, endpoint, user.Id, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Theory]
    [MemberData(nameof(Endpoints.AllData), MemberType = typeof(Endpoints))]
    public async Task Token_without_any_role_is_forbidden(string endpoint)
    {
        var user = (await SeedNumberedUsersAsync(1))[0];
        var client = Factory.CreateClientWithToken(TokenFactory.Create(role: null));

        var response = await Endpoints.CallAsync(client, endpoint, user.Id, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
