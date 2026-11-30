using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UsersApi.Core.Users;
using UsersApi.Infrastructure.Data;

namespace UsersApi.IntegrationTests.Infrastructure;

/// <summary>
/// Base for HTTP tests. Tests in one class share a database that is emptied before each test.
/// </summary>
public abstract class ApiTestBase(DatabaseFixture database) : IAsyncLifetime
{
    private ApiFactory? _factory;

    protected ApiFactory Factory => _factory ?? throw new InvalidOperationException("Test not initialized.");

    protected static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        _factory = await database.GetFactoryAsync(GetType());
        await WithDbAsync(async db =>
        {
            await db.Groups.ExecuteDeleteAsync(Ct);
            await db.Users.ExecuteDeleteAsync(Ct);
        });
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }

    protected HttpClient AdminClient() => Factory.CreateClientAs(TokenFactory.AdminRole);

    protected HttpClient ReaderClient() => Factory.CreateClientAs(TokenFactory.ReaderRole);

    protected async Task WithDbAsync(Func<AppDbContext, Task> action)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    /// <summary>Inserts users directly, bypassing the API. Returns them with assigned ids.</summary>
    protected async Task<IReadOnlyList<User>> SeedUsersAsync(params User[] users)
    {
        await WithDbAsync(async db =>
        {
            db.Users.AddRange(users);
            await db.SaveChangesAsync(Ct);
        });
        return users;
    }

    /// <summary>Creates fictional users named user01, user02 ... in id order.</summary>
    protected Task<IReadOnlyList<User>> SeedNumberedUsersAsync(int count, UserRole role = UserRole.User) =>
        SeedUsersAsync(Enumerable.Range(1, count)
            .Select(i => new User
            {
                Email = $"user{i:00}@example.test",
                Name = $"User {i:00}",
                Role = role,
                CreatedAt = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero),
            })
            .ToArray());
}
