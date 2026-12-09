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

    public CreateUserCommand ToCommand(string? callerId) => new(Email, Name, Role, callerId);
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

/// <summary>
/// One item in <see cref="CreateUsersBatchRequest"/>. Validated in <see cref="UserService"/>
/// so format errors and duplicates are reported together.
/// </summary>
public sealed class CreateUsersBatchItem
{
    public string? Email { get; init; }

    public string? Name { get; init; }

    public UserRole? Role { get; init; }

    public CreateUserCommand ToCommand(string? callerId) => new(Email, Name, Role, callerId);
}

/// <summary>Body of POST /v1/users/batch. Item format, count limits and duplicates are business rules in <see cref="UserService"/>.</summary>
public sealed class CreateUsersBatchRequest
{
    [Required]
    public IReadOnlyList<CreateUsersBatchItem?>? Users { get; init; }

    public IReadOnlyList<CreateUserCommand?> ToCommands(string? callerId) =>
        (Users ?? []).Select(u => u?.ToCommand(callerId)).ToList();
}
