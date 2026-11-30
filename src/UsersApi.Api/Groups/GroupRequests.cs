using System.ComponentModel.DataAnnotations;
using UsersApi.Core.Groups;

namespace UsersApi.Api.Groups;

public sealed class CreateGroupRequest
{
    [Required]
    public string? Name { get; init; }

    [Required]
    public string? JobRole { get; init; }

    public CreateGroupCommand ToCommand() => new(Name, JobRole);
}

public sealed class UpdateGroupRequest
{
    [Required]
    public string? Name { get; init; }

    [Required]
    public string? JobRole { get; init; }

    public UpdateGroupCommand ToCommand(int id) => new(id, Name, JobRole);
}
