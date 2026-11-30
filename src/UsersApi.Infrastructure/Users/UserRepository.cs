using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UsersApi.Core.Common;
using UsersApi.Core.Users;
using UsersApi.Infrastructure.Data;

namespace UsersApi.Infrastructure.Users;

internal sealed class UserRepository(AppDbContext db) : IUserRepository
{
    // SQLite extended error code SQLITE_CONSTRAINT_UNIQUE: a duplicate value in a unique index.
    private const int UniqueConstraintFailed = 2067;

    public Task<User?> UsersGetById(int id, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        UsersGetById(id, cancellationToken);

    public async Task<PagedResult<User>> UsersList(int page, int pageSize, CancellationToken cancellationToken)
    {
        var totalCount = await db.Users.CountAsync(cancellationToken);
        var items = await db.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>(items, page, pageSize, totalCount);
    }

    public Task<PagedResult<User>> ListAsync(int page, int pageSize, CancellationToken cancellationToken) =>
        UsersList(page, pageSize, cancellationToken);

    public Task<bool> UsersEmailExists(string email, int? excludeId, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(u => u.Email == email && (excludeId == null || u.Id != excludeId), cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken cancellationToken) =>
        UsersEmailExists(email, excludeId, cancellationToken);

    public async Task<Result<User>> UsersAdd(User user, CancellationToken cancellationToken)
    {
        db.Users.Add(user);
        return await SaveAsync(user, cancellationToken);
    }

    public Task<Result<User>> AddAsync(User user, CancellationToken cancellationToken) =>
        UsersAdd(user, cancellationToken);

    public async Task<Result<User>> UsersUpdate(int id, string name, string email, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is null)
        {
            return Result.NotFound($"User {id} was not found.").As<User>();
        }

        user.Name = name;
        user.Email = email;
        return await SaveAsync(user, cancellationToken);
    }

    public Task<Result<User>> UpdateAsync(int id, string name, string email, CancellationToken cancellationToken) =>
        UsersUpdate(id, name, email, cancellationToken);

    public async Task<Result<User>> UsersUpdateJobRole(int id, string jobRole, CancellationToken cancellationToken)
    {
        var affected = await db.Users
            .Where(user => user.Id == id &&
                (user.JobRole == jobRole || !db.Groups.Any(group => group.JobRole == user.JobRole)))
            .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.JobRole, jobRole), cancellationToken);

        if (affected > 0)
        {
            return Result.Success((await UsersGetById(id, cancellationToken))!);
        }

        if (await db.Users.AnyAsync(user => user.Id == id, cancellationToken))
        {
            return Result.Conflict("The job role cannot be changed while a group exists for the current job role.").As<User>();
        }

        return Result.NotFound($"User {id} was not found.").As<User>();
    }

    public Task<Result<User>> UpdateJobRoleAsync(int id, string jobRole, CancellationToken cancellationToken) =>
        UsersUpdateJobRole(id, jobRole, cancellationToken);

    public async Task<bool> UsersDelete(int id, CancellationToken cancellationToken) =>
        await db.Users.Where(u => u.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        UsersDelete(id, cancellationToken);

    private async Task<Result<User>> SaveAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return Result.Success(user);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException
        {
            SqliteExtendedErrorCode: UniqueConstraintFailed,
        })
        {
            // A concurrent request took the email between the check in the service and the save.
            db.ChangeTracker.Clear();
            return Result.Conflict($"Email {user.Email} is already used.").As<User>();
        }
    }
}
