using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.Core.Groups;

public interface IGroupRepository
{
    Task<Group?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Group?> GroupsGetById(int id, CancellationToken cancellationToken) =>
        GetByIdAsync(id, cancellationToken);

    Task<PagedResult<Group>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

    Task<PagedResult<Group>> GroupsList(int page, int pageSize, CancellationToken cancellationToken) =>
        ListAsync(page, pageSize, cancellationToken);

    Task<Result<Group>> AddAsync(Group group, CancellationToken cancellationToken);

    Task<Result<Group>> GroupsAdd(Group group, CancellationToken cancellationToken) =>
        AddAsync(group, cancellationToken);

    Task<Result<Group>> UpdateAsync(int id, string name, string jobRole, CancellationToken cancellationToken);

    Task<Result<Group>> GroupsUpdate(int id, string name, string jobRole, CancellationToken cancellationToken) =>
        UpdateAsync(id, name, jobRole, cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);

    Task<bool> GroupsDelete(int id, CancellationToken cancellationToken) =>
        DeleteAsync(id, cancellationToken);

    Task<PagedResult<User>> ListMembersAsync(string jobRole, int page, int pageSize, CancellationToken cancellationToken);

    Task<PagedResult<User>> GroupsListUsers(string jobRole, int page, int pageSize, CancellationToken cancellationToken) =>
        ListMembersAsync(jobRole, page, pageSize, cancellationToken);

    Task<PagedResult<Group>> ListForJobRoleAsync(string jobRole, int page, int pageSize, CancellationToken cancellationToken);

    Task<PagedResult<Group>> GroupsListForJobRole(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        ListForJobRoleAsync(jobRole, page, pageSize, cancellationToken);
}
