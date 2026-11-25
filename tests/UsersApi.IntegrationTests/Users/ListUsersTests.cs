using System.Net;
using System.Net.Http.Json;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Users;

/// <summary>A reader lists users page by page.</summary>
public sealed class ListUsersTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Fact]
    public async Task Without_paging_returns_first_20_users_ordered_by_id_with_total_count()
    {
        var seeded = await SeedNumberedUsersAsync(25);

        var response = await ReaderClient().GetAsync(new Uri("/v1/users", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var page = await response.Content.ReadFromJsonAsync<UserPageDto>(Ct);
        page.ShouldNotBeNull();
        page.Page.ShouldBe(1);
        page.PageSize.ShouldBe(20);
        page.TotalCount.ShouldBe(25);
        page.Items.Select(u => u.Id).ShouldBe(seeded.Take(20).Select(u => u.Id));
    }

    [Fact]
    public async Task Page_2_with_size_5_returns_users_6_to_10()
    {
        var seeded = await SeedNumberedUsersAsync(12);

        var page = await ReaderClient().GetFromJsonAsync<UserPageDto>("/v1/users?page=2&pageSize=5", Ct);

        page.ShouldNotBeNull();
        page.Items.Select(u => u.Email).ShouldBe(seeded.Skip(5).Take(5).Select(u => u.Email));
        page.TotalCount.ShouldBe(12);
    }

    [Theory]
    [InlineData("/v1/users?pageSize=101", "pageSize")]
    [InlineData("/v1/users?pageSize=0", "pageSize")]
    [InlineData("/v1/users?page=0", "page")]
    public async Task Invalid_paging_returns_400_naming_the_field(string url, string field)
    {
        var response = await ReaderClient().GetAsync(new Uri(url, UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await ProblemDetailsReader.ReadErrorFieldsAsync(response, Ct)).ShouldContain(field);
    }

    [Fact]
    public async Task Page_beyond_the_last_returns_empty_items_with_total_count()
    {
        await SeedNumberedUsersAsync(3);

        var page = await ReaderClient().GetFromJsonAsync<UserPageDto>("/v1/users?page=5&pageSize=10", Ct);

        page.ShouldNotBeNull();
        page.Items.ShouldBeEmpty();
        page.TotalCount.ShouldBe(3);
    }

    [Fact]
    public async Task Empty_database_returns_empty_page()
    {
        var page = await ReaderClient().GetFromJsonAsync<UserPageDto>("/v1/users", Ct);

        page.ShouldNotBeNull();
        page.Items.ShouldBeEmpty();
        page.TotalCount.ShouldBe(0);
    }
}
