using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wonga.Auth.Application.Common.Interfaces;
using Wonga.Auth.Infrastructure.Persistence;
using Wonga.Auth.Infrastructure.Services;

namespace Wonga.Auth.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AuthDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("AuthDb"),
                b => b.MigrationsAssembly(typeof(AuthDbContext).Assembly.FullName)));

        services.AddScoped<IAuthDbContext>(p => p.GetRequiredService<AuthDbContext>());
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddHttpClient<IUserServiceClient, UserServiceClient>(client =>
        {
            var usersBaseUrl = configuration["ServiceUrls:UsersService"]
                ?? "http://wonga-users-api:5002";
            client.BaseAddress = new Uri(usersBaseUrl);
        });

        return services;
    }
}
