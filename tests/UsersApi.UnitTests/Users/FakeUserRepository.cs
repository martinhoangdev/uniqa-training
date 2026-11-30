using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>In-memory repository for service tests. No database, no mocking library.</summary>
internal sealed class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users = [];
    private int _nextId = 1;

    public IReadOnlyList<User> Users => _users;

    public User Add(string email, string name, UserRole role = UserRole.User)
    {
        var user = new User { Id = _nextId++, Email = email, Name = name, Role = role, CreatedAt = DateTimeOffset.UnixEpoch };
        _users.Add(user);
        return user;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<PagedResult<User>> ListAsync(int page, int pageSize, CancellationToken cancellationToken) =>
        Task.FromResult(new PagedResult<User>(
            _users.OrderBy(u => u.Id).Skip((page - 1) * pageSize).Take(pageSize).ToList(), page, pageSize, _users.Count));

    public Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken cancellationToken) =>
        Task.FromResult(_users.Any(u => u.Email == email && u.Id != excludeId));

    public Task<Result<User>> AddAsync(User user, CancellationToken cancellationToken)
    {
        user.Id = _nextId++;
        _users.Add(user);
        return Task.FromResult(Result.Success(user));
    }

    public Task<IReadOnlyList<string>> FindExistingEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<string>>(_users.Where(u => emails.Contains(u.Email)).Select(u => u.Email).ToList());

    public Task<Result<IReadOnlyList<User>>> AddRangeAsync(IReadOnlyList<User> users, CancellationToken cancellationToken)
    {
        foreach (var user in users)
        {
            user.Id = _nextId++;
            _users.Add(user);
        }

        return Task.FromResult(Result.Success(users));
    }

    public Task<Result<User>> UpdateAsync(int id, string name, string email, CancellationToken cancellationToken)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return Task.FromResult(Result.NotFound().As<User>());
        }

        user.Name = name;
        user.Email = email;
        return Task.FromResult(Result.Success(user));
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_users.RemoveAll(u => u.Id == id) > 0);
}
