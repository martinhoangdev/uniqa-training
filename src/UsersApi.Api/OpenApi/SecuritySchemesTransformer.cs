using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using UsersApi.Api.Auth;

namespace UsersApi.Api.OpenApi;

/// <summary>
/// Declares how to authenticate: a pasted bearer token, or, when an authority is configured,
/// the OAuth 2.0 authorization code flow with PKCE used by the Scalar page.
/// </summary>
internal sealed class SecuritySchemesTransformer(IOptions<AuthOptions> authOptions) : IOpenApiDocumentTransformer
{
    public const string BearerScheme = "bearer";
    public const string OAuthScheme = "oauth2";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();

        var bearer = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Access token from the identity provider.",
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = BearerScheme },
        };
        document.Components.SecuritySchemes[BearerScheme] = bearer;
        document.SecurityRequirements.Add(new OpenApiSecurityRequirement { [bearer] = [] });

        var authority = authOptions.Value.Authority?.TrimEnd('/');
        if (!string.IsNullOrWhiteSpace(authority))
        {
            var oauth = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Description = "Sign in with the identity provider (authorization code with PKCE).",
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        // Keycloak endpoint layout; other providers set these through their own authority.
                        AuthorizationUrl = new Uri($"{authority}/protocol/openid-connect/auth"),
                        TokenUrl = new Uri($"{authority}/protocol/openid-connect/token"),
                        Scopes = new Dictionary<string, string> { ["openid"] = "OpenID Connect" },
                    },
                },
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = OAuthScheme },
            };
            document.Components.SecuritySchemes[OAuthScheme] = oauth;
            document.SecurityRequirements.Add(new OpenApiSecurityRequirement { [oauth] = ["openid"] });
        }

        return Task.CompletedTask;
    }
}
