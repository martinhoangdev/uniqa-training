using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests;

/// <summary>The API description and the interactive page are published when enabled.</summary>
public sealed class OpenApiTests(SqlServerFixture sqlServer)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Exposed_docs_publish_v1_paths_and_bearer_scheme()
    {
        await using var factory = CreateFactory(exposeDocs: true);

        var response = await factory.CreateClient().GetAsync(new Uri("/openapi/v1.json", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var document = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        var paths = document.GetProperty("paths").EnumerateObject().Select(p => p.Name).ToList();
        paths.ShouldContain("/v1/users");
        paths.ShouldContain("/v1/users/{id}");
        var scheme = document.GetProperty("components").GetProperty("securitySchemes").GetProperty("bearer");
        scheme.GetProperty("scheme").GetString().ShouldBe("bearer");
    }

    [Fact]
    public async Task Exposed_docs_serve_the_interactive_page()
    {
        await using var factory = CreateFactory(exposeDocs: true);

        var response = await factory.CreateClient().GetAsync(new Uri("/scalar", UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("text/html");
    }

    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/scalar")]
    public async Task Hidden_docs_return_404(string url)
    {
        await using var factory = CreateFactory(exposeDocs: false);

        var response = await factory.CreateClient().GetAsync(new Uri(url, UriKind.Relative), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private ApiFactory CreateFactory(bool exposeDocs) =>
        new(sqlServer.ConnectionStringFor("OpenApiTests_unused"),
            new Dictionary<string, string?> { ["Api:ExposeDocs"] = exposeDocs ? "true" : "false" });
}
