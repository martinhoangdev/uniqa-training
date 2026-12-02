using System.Net.Http.Json;

namespace UsersApi.IntegrationTests.Auth;

/// <summary>Every user endpoint, so access rules are checked on all of them.</summary>
internal static class Endpoints
{
    public const string List = "GET /v1/users";
    public const string Get = "GET /v1/users/{id}";
    public const string Create = "POST /v1/users";
    public const string Update = "PUT /v1/users/{id}";
    public const string Delete = "DELETE /v1/users/{id}";

    // List is a public endpoint, so it is not part of the token checks.
    public static readonly string[] All = [Get, Create, Update, Delete];
    public static readonly string[] Writes = [Create, Update, Delete];

    public static Task<HttpResponseMessage> CallAsync(HttpClient client, string endpoint, int id, CancellationToken ct) =>
        endpoint switch
        {
            List => client.GetAsync(new Uri("/v1/users", UriKind.Relative), ct),
            Get => client.GetAsync(new Uri($"/v1/users/{id}", UriKind.Relative), ct),
            Create => client.PostAsJsonAsync("/v1/users", new { email = $"new{Guid.NewGuid():N}@example.test", name = "New" }, ct),
            Update => client.PutAsJsonAsync($"/v1/users/{id}", new { email = "changed@example.test", name = "Changed" }, ct),
            Delete => client.DeleteAsync(new Uri($"/v1/users/{id}", UriKind.Relative), ct),
            _ => throw new ArgumentOutOfRangeException(nameof(endpoint), endpoint, null),
        };

    public static TheoryData<string> AllData() => new(All);

    public static TheoryData<string> WriteData() => new(Writes);
}
