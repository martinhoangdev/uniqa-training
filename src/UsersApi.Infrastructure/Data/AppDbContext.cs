using Microsoft.EntityFrameworkCore;
using UsersApi.Core.Users;

namespace UsersApi.Infrastructure.Data;

/// <summary>EF Core context. Used only inside the infrastructure project.</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
