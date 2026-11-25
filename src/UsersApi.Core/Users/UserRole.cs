namespace UsersApi.Core.Users;

/// <summary>What a user is allowed to do.</summary>
public enum UserRole
{
    /// <summary>Can read users only.</summary>
    User,

    /// <summary>Can read and change users.</summary>
    Admin,
}
