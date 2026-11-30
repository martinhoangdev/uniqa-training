namespace UsersApi.Api.Auth;

/// <summary>
/// Token validation settings. Provider agnostic: tokens from dotnet user-jwts locally,
/// any OIDC provider (for example Microsoft Entra ID or Keycloak) elsewhere, without code changes.
/// </summary>
public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>OIDC authority, for example http://localhost:8081/realms/users-api.</summary>
    public string? Authority { get; set; }

    /// <summary>Optional internal discovery URL when the API reaches the provider on another host.</summary>
    public string? MetadataAddress { get; set; }

    /// <summary>Optional issuer override when tokens carry a public URL different from the metadata host.</summary>
    public string? ValidIssuer { get; set; }

    public string Audience { get; set; } = "users-api";

    /// <summary>Claim carrying the roles as a flat array.</summary>
    public string RoleClaimType { get; set; } = "roles";

    public bool RequireHttpsMetadata { get; set; } = true;

    /// <summary>Public OAuth client used by the Scalar page to sign in.</summary>
    public string ScalarClientId { get; set; } = "users-api-scalar";
}
