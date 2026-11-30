namespace UsersApi.Core.Groups;

/// <summary>A group whose members are users with the same job role.</summary>
public class Group
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string JobRole { get; set; }
}
