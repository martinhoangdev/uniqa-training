using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UsersApi.Core.Users;
using UsersApi.Infrastructure.Data;
using UsersApi.Infrastructure.Users;

namespace UsersApi.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the database context and data access services.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        bool seed)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
            if (seed)
            {
                options
                    .UseSeeding((context, _) => UserSeeder.Seed(context))
                    .UseAsyncSeeding((context, _, cancellationToken) => UserSeeder.SeedAsync(context, cancellationToken));
            }
        });

        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
