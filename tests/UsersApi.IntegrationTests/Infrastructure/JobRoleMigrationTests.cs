using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using UsersApi.Core.Users;
using UsersApi.Infrastructure.Data;

namespace UsersApi.IntegrationTests.Infrastructure;

public sealed class JobRoleMigrationTests
{
    [Fact]
    public async Task Upgrade_preserves_users_and_authorization_roles_and_defaults_job_role()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new AppDbContext(options);
        var cancellationToken = TestContext.Current.CancellationToken;

        await db.Database.MigrateAsync("20261130101115_InitialCreate", cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            "INSERT INTO Users (Id, Email, Name, Role, CreatedAt) VALUES (7, 'existing@example.test', 'Existing', 'Admin', 0)",
            cancellationToken);

        await db.Database.MigrateAsync(cancellationToken);

        var user = await db.Users.SingleAsync(user => user.Id == 7, cancellationToken);
        user.Role.ShouldBe(UserRole.Admin);
        user.JobRole.ShouldBe("tester");
    }
}
