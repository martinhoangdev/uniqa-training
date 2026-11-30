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

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<PagedResult<User>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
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

    public Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(u => u.Email == email && (excludeId == null || u.Id != excludeId), cancellationToken);

    public async Task<Result<User>> AddAsync(User user, CancellationToken cancellationToken)
    {
        db.Users.Add(user);
        return await SaveAsync(user, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> FindExistingEmailsAsync(
        IReadOnlyCollection<string> emails,
        CancellationToken cancellationToken) =>
        await db.Users
            .Where(u => emails.Contains(u.Email))
            .Select(u => u.Email)
            .ToListAsync(cancellationToken);

    public async Task<Result<IReadOnlyList<User>>> AddRangeAsync(IReadOnlyList<User> users, CancellationToken cancellationToken)
    {
        // One SaveChanges is one transaction: either all users are stored or none.
        db.Users.AddRange(users);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return Result.Success(users);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException
        {
            SqliteExtendedErrorCode: UniqueConstraintFailed,
        })
        {
            db.ChangeTracker.Clear();
            return Result.Conflict("An email in the batch was taken by another request.").As<IReadOnlyList<User>>();
        }
    }

    public async Task<Result<User>> UpdateAsync(int id, string name, string email, CancellationToken cancellationToken)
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

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        await db.Users.Where(u => u.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;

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
