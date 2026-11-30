using System.ComponentModel.DataAnnotations;
using UsersApi.Core.Users;

namespace UsersApi.Api.Users;

// Requests are classes with properties, not positional records: validation errors of record
// constructor parameters would use C# names (Email) instead of JSON names (email).

/// <summary>
/// Body of POST /v1/users. Only the shape is validated here; trimming, lengths and
/// uniqueness are business rules in <see cref="UserService"/>.
/// </summary>
public sealed class CreateUserRequest
{
    [Required]
    [EmailAddress]
    public string? Email { get; init; }

    [Required]
    public string? Name { get; init; }

    public UserRole? Role { get; init; }

    public string? JobRole { get; init; }

    public CreateUserCommand ToCommand(string? callerId) => new(Email, Name, Role, callerId, JobRole);
}

/// <summary>Body of PUT /v1/users/{id}/job-role.</summary>
public sealed class UpdateJobRoleRequest
{
    [Required]
    public string? JobRole { get; init; }

    public UpdateJobRoleCommand ToCommand(int id) => new(id, JobRole);
}

/// <summary>Body of PUT /v1/users/{id}. The role cannot be changed here.</summary>
public sealed class UpdateUserRequest
{
    [Required]
    [EmailAddress]
    public string? Email { get; init; }

    [Required]
    public string? Name { get; init; }

    public UpdateUserCommand ToCommand(int id, string? callerId) => new(id, Email, Name, callerId);
}
