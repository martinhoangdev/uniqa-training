using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using UsersApi.Core.Users;

namespace UsersApi.IntegrationTests.Infrastructure;

public sealed class MigrationTests(DatabaseFixture database) : ApiTestBase(database)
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

    [Fact]
    public async Task Duplicate_email_fails_with_the_error_code_the_repository_maps_to_409()
    {
        await SeedUsersAsync(NewUser("same@example.test"));

        var ex = await Should.ThrowAsync<DbUpdateException>(() => SeedUsersAsync(NewUser("same@example.test")));

        // UserRepository turns SQLITE_CONSTRAINT_UNIQUE (2067) into 409 when two requests race for one email.
        ex.InnerException.ShouldBeOfType<SqliteException>().SqliteExtendedErrorCode.ShouldBe(2067);
    }

    private static User NewUser(string email) => new()
    {
        Email = email,
        Name = "Unique Check",
        CreatedAt = DateTimeOffset.UnixEpoch,
    };
}
