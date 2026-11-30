namespace UsersApi.Core.Users;

/// <summary>Input for creating a user. Values are raw, the service trims and validates them.</summary>
public sealed record CreateUserCommand(string? Email, string? Name, UserRole? Role, string? CallerId, string? JobRole = null);

/// <summary>Input for updating name and email of a user.</summary>
public sealed record UpdateUserCommand(int Id, string? Email, string? Name, string? CallerId);

/// <summary>Input for changing a user's job role.</summary>
public sealed record UpdateJobRoleCommand(int Id, string? JobRole);
