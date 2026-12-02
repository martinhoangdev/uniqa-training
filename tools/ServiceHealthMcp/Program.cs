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
    [Description("Vráti aktuálny stav lokálne spusteného UsersApi: celkový stav (Healthy, Degraded, " +
                 "Unhealthy) a stav jednotlivých kontrol, napríklad databázy. Použi, keď sa používateľ " +
                 "pýta, či API beží alebo či je dostupná jeho databáza. Nepoužívaj na údaje o " +
                 "používateľoch. Verziu ani čas nasadenia nevracia. Len čítanie, nič nemení.")]
    public static async Task<string> GetServiceHealth(HttpClient http, CancellationToken cancellationToken)
    {
        try
        {
            // /health vracia 503, keď je služba nezdravá, telo s detailmi je aj vtedy.
            using var response = await http.GetAsync(new Uri("/health", UriKind.Relative), cancellationToken);
            var report = await response.Content.ReadFromJsonAsync<HealthReport>(cancellationToken);
            if (report is null)
            {
                return $"UsersApi vrátilo HTTP {(int)response.StatusCode} bez tela.";
            }

            var checks = string.Join(", ", report.Entries.Select(e => $"{e.Key}: {e.Value.Status}"));
            return $"UsersApi: {report.Status} (HTTP {(int)response.StatusCode}). Kontroly: {checks}.";
        }
        catch (HttpRequestException ex)
        {
            return $"UsersApi na {http.BaseAddress} nie je dostupné: {ex.Message}";
        }
    }
}

internal sealed record HealthReport(string Status, Dictionary<string, HealthEntry> Entries);

internal sealed record HealthEntry(string Status, string? Description);
