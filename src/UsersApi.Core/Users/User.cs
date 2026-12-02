namespace UsersApi.Core.Users;

/// <summary>A person in the fictional company.</summary>
public class User
{
    public int Id { get; set; }

    /// <summary>Trimmed, lowercased and unique.</summary>
    public required string Email { get; set; }

    public required string Name { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    /// <summary>Optional. Existing users have none.</summary>
    public string? PhoneNumber { get; set; }

    /// <summary>Set once on creation.</summary>
    public DateTimeOffset CreatedAt { get; set; }
}
