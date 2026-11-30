using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UsersApi.Api.Auth;
using UsersApi.Api.Health;
using UsersApi.Api.OpenApi;
using UsersApi.Core.Users;
using UsersApi.Infrastructure;
using UsersApi.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

var authOptions = builder.Configuration.GetSection(AuthOptions.SectionName).Get<AuthOptions>() ?? new AuthOptions();
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));
var exposeDocs = builder.Configuration.GetValue<bool>("Api:ExposeDocs");
var connectionString = builder.Configuration.GetConnectionString("Users")
    ?? throw new InvalidOperationException("Connection string 'Users' is not configured.");

builder.Services
    .AddControllers(options =>
        // Validation errors use the JSON property names (email, name), not the C# names.
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure(connectionString, builder.Configuration.GetValue<bool>("Seed:Enabled"));
builder.Services.AddSingleton(new EmailDomainPolicy(
    builder.Configuration.GetSection(EmailDomainPolicy.ConfigurationKey).Get<string[]>()));
builder.Services.AddScoped<UserService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authOptions.Authority;
        if (!string.IsNullOrWhiteSpace(authOptions.MetadataAddress))
        {
            options.MetadataAddress = authOptions.MetadataAddress;
        }

        options.Audience = authOptions.Audience;
        options.RequireHttpsMetadata = authOptions.RequireHttpsMetadata;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.RoleClaimType = authOptions.RoleClaimType;
        options.TokenValidationParameters.NameClaimType = "preferred_username";
        if (!string.IsNullOrWhiteSpace(authOptions.ValidIssuer))
        {
            options.TokenValidationParameters.ValidIssuer = authOptions.ValidIssuer;
        }

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                AuthLog.TokenRejected(
                    AuthLogger(context.HttpContext),
                    context.Request.Method,
                    context.Request.Path,
                    context.Exception.GetType().Name);
                return Task.CompletedTask;
            },
            OnForbidden = context =>
            {
                AuthLog.Forbidden(
                    AuthLogger(context.HttpContext),
                    context.Request.Method,
                    context.Request.Path,
                    context.HttpContext.User.FindFirst("sub")?.Value);
                return Task.CompletedTask;
            },
        };
    });
builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy(Policies.UsersRead, policy => policy.RequireRole(Policies.AdminRole, Policies.ReaderRole))
    .AddPolicy(Policies.UsersWrite, policy => policy.RequireRole(Policies.AdminRole));
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<SecuritySchemesTransformer>());
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("database");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

if (exposeDocs)
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("users-api");
        if (!string.IsNullOrWhiteSpace(authOptions.Authority))
        {
            options
                .AddPreferredSecuritySchemes(SecuritySchemesTransformer.OAuthScheme)
                .AddAuthorizationCodeFlow(SecuritySchemesTransformer.OAuthScheme, flow =>
                {
                    flow.ClientId = authOptions.ScalarClientId;
                    flow.Pkce = Pkce.Sha256;
                    flow.SelectedScopes = ["openid"];
                });
        }
    }).AllowAnonymous();
}
app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = HealthResponseWriter.WriteAsync })
    .AllowAnonymous();

await app.RunAsync();

static ILogger AuthLogger(HttpContext context) =>
    context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("UsersApi.Auth");

/// <summary>Entry point, public so integration tests can host the API.</summary>
public partial class Program;
