namespace UsersApi.Api.Auth;

/// <summary>Authorization policies and the roles they accept.</summary>
public static class Policies
{
    public const string UsersRead = "users.read";
    public const string UsersWrite = "users.write";

    public const string AdminRole = "admin";
    public const string ReaderRole = "user";
}
