using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wonga.Users.Application.Common.Interfaces;
using Wonga.Users.Infrastructure.Persistence;

namespace Wonga.Users.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<UsersDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("UsersDb"),
                b => b.MigrationsAssembly(typeof(UsersDbContext).Assembly.FullName)));

        services.AddScoped<IUsersDbContext>(p => p.GetRequiredService<UsersDbContext>());

        return services;
    }
}
