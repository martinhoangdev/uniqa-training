using Microsoft.EntityFrameworkCore;
using UsersApi.Core.Groups;
using UsersApi.Core.Users;

namespace UsersApi.Infrastructure.Data;

/// <summary>EF Core context. Used only inside the infrastructure project.</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Group> Groups => Set<Group>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite has no date type. Stored as UTC ticks, DateTimeOffset keeps full precision and can be
        // compared and sorted in queries; stored as text (the default), EF Core refuses such queries.
        // The offset is not kept: values come back in UTC, which is the same instant.
        configurationBuilder.Properties<DateTimeOffset>().HaveConversion<UtcTicksConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
