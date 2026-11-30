using Microsoft.EntityFrameworkCore;
using UsersApi.Core.Common;
using UsersApi.Core.Groups;
using UsersApi.Core.Users;
using UsersApi.Infrastructure.Data;

namespace UsersApi.Infrastructure.Users;

internal sealed class GroupRepository(AppDbContext db) : IGroupRepository
{
    public Task<Group?> GroupsGetById(int id, CancellationToken cancellationToken) =>
        db.Groups.AsNoTracking().FirstOrDefaultAsync(group => group.Id == id, cancellationToken);

    public Task<Group?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        GroupsGetById(id, cancellationToken);

    public async Task<PagedResult<Group>> GroupsList(int page, int pageSize, CancellationToken cancellationToken)
    {
        var totalCount = await db.Groups.CountAsync(cancellationToken);
        var items = await db.Groups
            .AsNoTracking()
            .OrderBy(group => group.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Group>(items, page, pageSize, totalCount);
    }

    public Task<PagedResult<Group>> ListAsync(int page, int pageSize, CancellationToken cancellationToken) =>
        GroupsList(page, pageSize, cancellationToken);

    public async Task<Result<Group>> GroupsAdd(Group group, CancellationToken cancellationToken)
    {
        db.Groups.Add(group);
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success(group);
    }

    public Task<Result<Group>> AddAsync(Group group, CancellationToken cancellationToken) =>
        GroupsAdd(group, cancellationToken);

    public async Task<Result<Group>> GroupsUpdate(
        int id,
        string name,
        string jobRole,
        CancellationToken cancellationToken)
    {
        var group = await db.Groups.FirstOrDefaultAsync(group => group.Id == id, cancellationToken);
        if (group is null)
        {
            return Result.NotFound($"Group {id} was not found.").As<Group>();
        }

        group.Name = name;
        group.JobRole = jobRole;
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success(group);
    }

    public Task<Result<Group>> UpdateAsync(int id, string name, string jobRole, CancellationToken cancellationToken) =>
        GroupsUpdate(id, name, jobRole, cancellationToken);

    public async Task<bool> GroupsDelete(int id, CancellationToken cancellationToken) =>
        await db.Groups.Where(group => group.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        GroupsDelete(id, cancellationToken);

    public async Task<PagedResult<User>> GroupsListUsers(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var members = db.Users.AsNoTracking().Where(user => user.JobRole == jobRole);
        var totalCount = await members.CountAsync(cancellationToken);
        var items = await members
            .OrderBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>(items, page, pageSize, totalCount);
    }

    public Task<PagedResult<User>> ListMembersAsync(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        GroupsListUsers(jobRole, page, pageSize, cancellationToken);

    public async Task<PagedResult<Group>> GroupsListForJobRole(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var matchingGroups = db.Groups.AsNoTracking().Where(group => group.JobRole == jobRole);
        var totalCount = await matchingGroups.CountAsync(cancellationToken);
        var items = await matchingGroups
            .OrderBy(group => group.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Group>(items, page, pageSize, totalCount);
    }

    public Task<PagedResult<Group>> ListForJobRoleAsync(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        GroupsListForJobRole(jobRole, page, pageSize, cancellationToken);
}
