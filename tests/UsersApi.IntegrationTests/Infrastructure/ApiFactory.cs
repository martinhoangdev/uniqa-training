using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace UsersApi.IntegrationTests.Infrastructure;

/// <summary>Hosts the API in memory against one test database, trusting <see cref="TokenFactory"/>.</summary>
public sealed class ApiFactory(string connectionString, IReadOnlyDictionary<string, string?>? settings = null)
    : WebApplicationFactory<Program>
{
    public string ConnectionString { get; } = connectionString;

    public HttpClient CreateClientAs(string? role) =>
        CreateClientWithToken(TokenFactory.Create(role));

    public HttpClient CreateClientWithToken(string? token)
    {
        var client = CreateClient();
        if (token is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Users", ConnectionString);
        builder.UseSetting("Seed:Enabled", "false");
        foreach (var (key, value) in settings ?? new Dictionary<string, string?>())
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureTestServices(services =>
            services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = null;
                options.MetadataAddress = string.Empty;
                options.Configuration = new OpenIdConnectConfiguration { Issuer = TokenFactory.Issuer };
                options.TokenValidationParameters.ValidIssuer = TokenFactory.Issuer;
                options.TokenValidationParameters.ValidAudience = TokenFactory.Audience;
                options.TokenValidationParameters.IssuerSigningKey = TokenFactory.SigningKey;
            }));
    }
}
