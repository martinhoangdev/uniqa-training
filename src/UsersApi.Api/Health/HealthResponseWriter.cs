using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace UsersApi.Api.Health;

/// <summary>Writes the health report as JSON: overall status and one entry per check.</summary>
internal static class HealthResponseWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        var body = new
        {
            status = report.Status.ToString(),
            entries = report.Entries.ToDictionary(
                e => e.Key,
                e => new { status = e.Value.Status.ToString(), description = e.Value.Description }),
        };

        context.Response.ContentType = "application/json";
        return context.Response.WriteAsJsonAsync(body, JsonOptions, context.RequestAborted);
    }
}
