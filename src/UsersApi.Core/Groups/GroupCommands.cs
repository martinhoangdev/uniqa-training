namespace UsersApi.Core.Groups;

public sealed record CreateGroupCommand(string? Name, string? JobRole);

public sealed record UpdateGroupCommand(int Id, string? Name, string? JobRole);
