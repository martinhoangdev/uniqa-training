using UsersApi.Core.Common;

namespace UsersApi.Core.Users;

/// <summary>Data access for users. Implemented in the infrastructure project.</summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>Returns users ordered by id.</summary>
    Task<PagedResult<User>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>True when another user (not <paramref name="excludeId"/>) already has the email.</summary>
    Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken cancellationToken);

    /// <summary>Stores a new user. Returns Conflict when the email is taken concurrently.</summary>
    Task<Result<User>> AddAsync(User user, CancellationToken cancellationToken);

    /// <summary>Returns those of <paramref name="emails"/> that some user already has. One query.</summary>
    Task<IReadOnlyList<string>> FindExistingEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken);

    /// <summary>Stores all users in one transaction. Returns Conflict when an email is taken concurrently.</summary>
    Task<Result<IReadOnlyList<User>>> AddRangeAsync(IReadOnlyList<User> users, CancellationToken cancellationToken);

    /// <summary>Updates name and email. Returns NotFound or Conflict.</summary>
    Task<Result<User>> UpdateAsync(int id, string name, string email, CancellationToken cancellationToken);

    /// <summary>Deletes the user. Returns false when it does not exist.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
