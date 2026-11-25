using System.Collections.Concurrent;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UsersApi.Infrastructure.Data;
using UsersApi.IntegrationTests.Infrastructure;

[assembly: AssemblyFixture(typeof(SqlServerFixture))]

namespace UsersApi.IntegrationTests.Infrastructure;

/// <summary>
/// Shared SQL Server for the test run. Each test class gets its own database,
/// created by applying all migrations and dropped at the end of the run.
/// </summary>
public sealed class SqlServerFixture : IAsyncLifetime
{
    private const string ConnectionStringVariable = "USERSAPI_TEST_SQL";

    private readonly string _connectionString =
        Environment.GetEnvironmentVariable(ConnectionStringVariable)
        ?? throw new InvalidOperationException($"{ConnectionStringVariable} is not set.");

    private readonly ConcurrentDictionary<Type, Lazy<Task<ApiFactory>>> _factories = new();

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public string ConnectionStringFor(string databaseName) =>
        new SqlConnectionStringBuilder(_connectionString)
        {
            InitialCatalog = databaseName,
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
    }

    private async Task<ApiFactory> CreateFactoryAsync(Type testClass)
    {
        var databaseName = $"{testClass.Name}_{Guid.NewGuid():N}"[..Math.Min(100, testClass.Name.Length + 33)];
        var factory = new ApiFactory(ConnectionStringFor(databaseName));
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        return factory;
    }
}
