using System.Net.Http.Json;
using System.Text.Json;

namespace UsersApi.IntegrationTests.Infrastructure;

/// <summary>Response shapes as the client sees them (contracts/openapi-v1.yaml).</summary>
public sealed record UserDto(int Id, string Email, string Name, string Role, DateTimeOffset CreatedAt, string JobRole = "tester");

public sealed record UserPageDto(IReadOnlyList<UserDto> Items, int Page, int PageSize, int TotalCount);

public sealed record GroupDto(int Id, string Name, string JobRole);

public sealed record GroupPageDto(IReadOnlyList<GroupDto> Items, int Page, int PageSize, int TotalCount);

public static class ProblemDetailsReader
{
    /// <summary>Returns the field names listed in a validation problem response.</summary>
    public static async Task<IReadOnlyList<string>> ReadErrorFieldsAsync(HttpResponseMessage response, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(response);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        return json.TryGetProperty("errors", out var errors)
            ? errors.EnumerateObject().Select(p => p.Name).ToList()
            : [];
    }
}
