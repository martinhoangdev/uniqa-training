using System.Collections.Concurrent;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UsersApi.Infrastructure.Data;
using UsersApi.IntegrationTests.Infrastructure;

[assembly: AssemblyFixture(typeof(DatabaseFixture))]

namespace UsersApi.IntegrationTests.Infrastructure;

/// <summary>
/// SQLite databases for the test run, no server needed. Each test class gets its own
/// database file, created by applying all migrations and deleted at the end of the run.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), "usersapi-tests", Guid.NewGuid().ToString("N"));

    private readonly ConcurrentDictionary<Type, Lazy<Task<ApiFactory>>> _factories = new();

    public ValueTask InitializeAsync()
    {
        Directory.CreateDirectory(_directory);
        return ValueTask.CompletedTask;
    }

    public string ConnectionStringFor(string databaseName) =>
        new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(_directory, $"{databaseName}.db"),
        }.ConnectionString;

    /// <summary>Returns the API host for a test class, creating and migrating its database once.</summary>
    public Task<ApiFactory> GetFactoryAsync(Type testClass) =>
        _factories.GetOrAdd(testClass, type => new Lazy<Task<ApiFactory>>(() => CreateFactoryAsync(type))).Value;

    public async ValueTask DisposeAsync()
    {
        foreach (var factory in _factories.Values.Where(f => f.IsValueCreated))
        {
            var api = await factory.Value;
            await using (var scope = api.Services.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
            }

            await api.DisposeAsync();
        }

        SqliteConnection.ClearAllPools();
        try
        {
            Directory.Delete(_directory, recursive: true);
        }
        catch (IOException)
        {
            // A file still locked on Windows stays in the temp folder; it does not affect the next run.
        }
    }

    private async Task<ApiFactory> CreateFactoryAsync(Type testClass)
    {
        var factory = new ApiFactory(ConnectionStringFor($"{testClass.Name}_{Guid.NewGuid():N}"));
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        return factory;
    }
}
