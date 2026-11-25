using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace UsersApi.IntegrationTests.Infrastructure;

/// <summary>Mints access tokens for tests without a running identity provider.</summary>
public static class TokenFactory
{
    public const string Issuer = "https://test-issuer.example.test";
    public const string Audience = "users-api";
    public const string AdminRole = "admin";
    public const string ReaderRole = "user";

    public static readonly SecurityKey SigningKey =
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes("test-signing-key-demo-only-0123456789abcdef"));

    /// <summary>A key the API does not trust.</summary>
    public static readonly SecurityKey UntrustedKey =
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes("untrusted-signing-key-demo-only-9876543210"));

    public static string Create(
        string? role,
        TimeSpan? lifetime = null,
        string issuer = Issuer,
        string audience = Audience,
        SecurityKey? key = null,
        string subject = "test-user")
    {
        var now = DateTime.UtcNow;
        var expires = now + (lifetime ?? TimeSpan.FromMinutes(10));
        var claims = new List<Claim> { new("sub", subject), new("preferred_username", subject) };
        if (role is not null)
        {
            claims.Add(new Claim("roles", role));
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = expires < now ? expires.AddMinutes(-10) : now,
            IssuedAt = expires < now ? expires.AddMinutes(-10) : now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(key ?? SigningKey, SecurityAlgorithms.HmacSha256),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    /// <summary>A token that expired an hour ago, beyond the default clock skew.</summary>
    public static string CreateExpired(string role) => Create(role, TimeSpan.FromHours(-1));
}
