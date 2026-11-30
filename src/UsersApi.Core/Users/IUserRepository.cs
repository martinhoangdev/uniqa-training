using UsersApi.Core.Common;

namespace UsersApi.Core.Users;

/// <summary>Data access for users. Implemented in the infrastructure project.</summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<User?> UsersGetById(int id, CancellationToken cancellationToken) =>
        GetByIdAsync(id, cancellationToken);

    /// <summary>Returns users ordered by id.</summary>
    Task<PagedResult<User>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

    Task<PagedResult<User>> UsersList(int page, int pageSize, CancellationToken cancellationToken) =>
        ListAsync(page, pageSize, cancellationToken);

    /// <summary>True when another user (not <paramref name="excludeId"/>) already has the email.</summary>
    Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken cancellationToken);

    Task<bool> UsersEmailExists(string email, int? excludeId, CancellationToken cancellationToken) =>
        EmailExistsAsync(email, excludeId, cancellationToken);

    /// <summary>Stores a new user. Returns Conflict when the email is taken concurrently.</summary>
    Task<Result<User>> AddAsync(User user, CancellationToken cancellationToken);

    Task<Result<User>> UsersAdd(User user, CancellationToken cancellationToken) =>
        AddAsync(user, cancellationToken);

    /// <summary>Updates name and email. Returns NotFound or Conflict.</summary>
    Task<Result<User>> UpdateAsync(int id, string name, string email, CancellationToken cancellationToken);

    Task<Result<User>> UsersUpdate(int id, string name, string email, CancellationToken cancellationToken) =>
        UpdateAsync(id, name, email, cancellationToken);

    /// <summary>Changes the job role unless a group currently exists for the user's role.</summary>
    Task<Result<User>> UpdateJobRoleAsync(int id, string jobRole, CancellationToken cancellationToken);

    Task<Result<User>> UsersUpdateJobRole(int id, string jobRole, CancellationToken cancellationToken) =>
        UpdateJobRoleAsync(id, jobRole, cancellationToken);

    /// <summary>Deletes the user. Returns false when it does not exist.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);

    Task<bool> UsersDelete(int id, CancellationToken cancellationToken) =>
        DeleteAsync(id, cancellationToken);
}
