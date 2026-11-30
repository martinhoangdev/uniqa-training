namespace UsersApi.Core.Users;

/// <summary>A person in the fictional company.</summary>
public class User
{
    public int Id { get; set; }

    /// <summary>Trimmed, lowercased and unique.</summary>
    public required string Email { get; set; }

    public required string Name { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    public string JobRole { get; set; } = "tester";

    /// <summary>Set once on creation.</summary>
    public DateTimeOffset CreatedAt { get; set; }
}
