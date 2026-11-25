using System.Net;
using Shouldly;
using UsersApi.IntegrationTests.Infrastructure;

namespace UsersApi.IntegrationTests.Auth;

/// <summary>Every user endpoint rejects callers without a valid token with 401.</summary>
public sealed class AuthenticationTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    public static TheoryData<string, string> InvalidTokenCases()
    {
        var data = new TheoryData<string, string>();
        foreach (var endpoint in Endpoints.All)
        {
            foreach (var tokenCase in new[] { "none", "expired", "wrong-audience", "wrong-issuer", "untrusted-key" })
            {
                data.Add(endpoint, tokenCase);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(InvalidTokenCases))]
    public async Task Invalid_or_missing_token_returns_401(string endpoint, string tokenCase)
    {
        var user = (await SeedNumberedUsersAsync(1))[0];
        var token = tokenCase switch
        {
            "none" => null,
            "expired" => TokenFactory.CreateExpired(TokenFactory.AdminRole),
            "wrong-audience" => TokenFactory.Create(TokenFactory.AdminRole, audience: "another-api"),
            "wrong-issuer" => TokenFactory.Create(TokenFactory.AdminRole, issuer: "https://evil.example.test"),
            "untrusted-key" => TokenFactory.Create(TokenFactory.AdminRole, key: TokenFactory.UntrustedKey),
            _ => throw new ArgumentOutOfRangeException(nameof(tokenCase)),
        };

        var response = await Endpoints.CallAsync(Factory.CreateClientWithToken(token), endpoint, user.Id, Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
