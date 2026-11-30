using UsersApi.Core.Common;
using UsersApi.Core.Groups;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

internal sealed class FakeGroupRepository : IGroupRepository
{
    private readonly List<Group> _groups = [];
    private int _nextId = 1;

    public Task<Group?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_groups.FirstOrDefault(group => group.Id == id));

    public Task<PagedResult<Group>> ListAsync(int page, int pageSize, CancellationToken cancellationToken) =>
        Task.FromResult(Page(_groups, page, pageSize));

    public Task<Result<Group>> AddAsync(Group group, CancellationToken cancellationToken)
    {
        group.Id = _nextId++;
        _groups.Add(group);
        return Task.FromResult(Result.Success(group));
    }

    public Task<Result<Group>> UpdateAsync(int id, string name, string jobRole, CancellationToken cancellationToken)
    {
        var group = _groups.FirstOrDefault(item => item.Id == id);
        if (group is null)
        {
            return Task.FromResult(Result.NotFound().As<Group>());
        }

        group.Name = name;
        group.JobRole = jobRole;
        return Task.FromResult(Result.Success(group));
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_groups.RemoveAll(group => group.Id == id) > 0);

    public Task<PagedResult<User>> ListMembersAsync(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        Task.FromResult(new PagedResult<User>([], page, pageSize, 0));

    public Task<PagedResult<Group>> ListForJobRoleAsync(
        string jobRole,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        Task.FromResult(Page(_groups.Where(group => group.JobRole == jobRole).ToList(), page, pageSize));

    private static PagedResult<T> Page<T>(IReadOnlyList<T> items, int page, int pageSize) =>
        new(items.Skip((page - 1) * pageSize).Take(pageSize).ToList(), page, pageSize, items.Count);
}
