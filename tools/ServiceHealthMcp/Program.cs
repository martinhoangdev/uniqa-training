using System.ComponentModel;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// stdio: všetky logy idú na stderr, stdout patrí protokolu
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

var baseUrl = Environment.GetEnvironmentVariable("HEALTH_BASE_URL") ?? "http://localhost:8080";
builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(baseUrl) });

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
internal static class HealthTools
{
    [McpServerTool(Name = "get_service_health")]
    [Description("Vráti aktuálny stav zdravia jednej internej služby (up/down, verzia, " +
                 "čas posledného nasadenia). Použi, keď sa používateľ pýta, či služba beží " +
                 "alebo aká verzia je nasadená. Len čítanie, nič nemení.")]
    public static async Task<string> GetServiceHealth(
        HttpClient http,
        [Description("Názov služby, napr. 'payments' alebo 'auth'")] string service,
        CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(
            $"/health/{Uri.EscapeDataString(service)}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return $"Služba '{service}' nenájdená (HTTP {(int)response.StatusCode}).";
        }

        var data = await response.Content.ReadFromJsonAsync<HealthInfo>(cancellationToken);
        return $"Služba {service}: {data?.Status}, verzia {data?.Version}, nasadená {data?.DeployedAt}";
    }
}

internal sealed record HealthInfo(string Status, string Version, string DeployedAt);
