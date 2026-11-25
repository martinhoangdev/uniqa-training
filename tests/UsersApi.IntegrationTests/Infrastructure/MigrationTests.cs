using Microsoft.EntityFrameworkCore;
using Shouldly;
using UsersApi.Core.Users;

namespace UsersApi.IntegrationTests.Infrastructure;

public sealed class MigrationTests(SqlServerFixture sqlServer) : ApiTestBase(sqlServer)
{
    [Fact]
    public async Task All_migrations_are_applied_to_an_empty_database()
    {
        await WithDbAsync(async db =>
        {
            (await db.Database.GetPendingMigrationsAsync(Ct)).ShouldBeEmpty();
            (await db.Database.GetAppliedMigrationsAsync(Ct)).ShouldContain(m => m.EndsWith("_InitialCreate", StringComparison.Ordinal));
        });
    }

    [Fact]
    public async Task Email_is_unique_in_the_database()
    {
        await SeedUsersAsync(NewUser("same@example.test"));

        await Should.ThrowAsync<DbUpdateException>(() => SeedUsersAsync(NewUser("same@example.test")));
    }

    private static User NewUser(string email) => new()
    {
        Email = email,
        Name = "Unique Check",
        CreatedAt = DateTimeOffset.UnixEpoch,
    };
}
