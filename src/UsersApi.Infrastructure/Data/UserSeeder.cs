using Microsoft.EntityFrameworkCore;
using UsersApi.Core.Users;

namespace UsersApi.Infrastructure.Data;

/// <summary>Fictional seed data. Emails use the reserved domain example.test.</summary>
internal static class UserSeeder
{
    private static readonly DateTimeOffset SeedTime = new(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

    private static readonly (string Name, UserRole Role)[] People =
    [
        ("Anna Novak", UserRole.Admin),
        ("Peter Horvath", UserRole.Admin),
        ("Jana Kovacova", UserRole.User),
        ("Martin Varga", UserRole.User),
        ("Eva Tothova", UserRole.User),
        ("Tomas Nagy", UserRole.User),
        ("Lucia Balazova", UserRole.User),
        ("Michal Molnar", UserRole.User),
        ("Zuzana Simkova", UserRole.User),
        ("Juraj Polak", UserRole.User),
        ("Katarina Kralova", UserRole.User),
        ("Lukas Hudak", UserRole.User),
        ("Petra Urbanova", UserRole.User),
        ("Marek Benko", UserRole.User),
        ("Simona Lukacova", UserRole.User),
        ("Filip Kocur", UserRole.User),
        ("Veronika Mazurova", UserRole.User),
        ("Adam Sedlak", UserRole.User),
        ("Barbora Zelena", UserRole.User),
        ("Daniel Fiala", UserRole.User),
        ("Monika Rybarova", UserRole.User),
        ("Roman Kubik", UserRole.User),
        ("Ivana Ondrova", UserRole.User),
        ("Jakub Mraz", UserRole.User),
        ("Klara Bielik", UserRole.User),
    ];

    public static void Seed(DbContext context)
    {
        var users = context.Set<User>();
        if (users.Any())
        {
            return;
        }

        users.AddRange(CreateUsers());
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var users = context.Set<User>();
        if (await users.AnyAsync(cancellationToken))
        {
            return;
        }

        users.AddRange(CreateUsers());
        await context.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<User> CreateUsers() =>
        People.Select(p => new User
        {
            Name = p.Name,
            Email = p.Name.Replace(' ', '.').ToLowerInvariant() + "@example.test",
            Role = p.Role,
            CreatedAt = SeedTime,
        });
}
