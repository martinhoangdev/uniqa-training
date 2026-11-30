namespace UsersApi.Core.Users;

/// <summary>Whether an email is free. <see cref="Email"/> is the normalized form.</summary>
public sealed record EmailAvailability(string Email, bool Available);
