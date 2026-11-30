namespace UsersApi.Core.Users;

/// <summary>
/// Email domains that new emails must not use. A blocked domain also blocks its subdomains:
/// burner.test blocks mail.burner.test, but not notburner.test.
/// </summary>
public sealed class EmailDomainPolicy
{
    public const string ConfigurationKey = "Users:BlockedEmailDomains";

    private readonly string[] _blockedDomains;

    public EmailDomainPolicy(IEnumerable<string>? blockedDomains)
    {
        _blockedDomains = (blockedDomains ?? [])
            .Select(d => d.Trim().ToLowerInvariant())
            .Where(d => d.Length > 0)
            .ToArray();
    }

    /// <summary>Nothing is blocked. Used when the configuration has no list.</summary>
    public static EmailDomainPolicy None { get; } = new([]);

    /// <summary>True when the domain of a normalized email is blocked.</summary>
    public bool IsBlocked(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        var domain = email[(email.LastIndexOf('@') + 1)..];
        return _blockedDomains.Any(blocked =>
            domain == blocked || domain.EndsWith("." + blocked, StringComparison.Ordinal));
    }
}
