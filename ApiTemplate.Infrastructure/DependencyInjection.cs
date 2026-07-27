using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Application.Abstractions.Wallet;
using ApiTemplate.Infrastructure.Identity;
using ApiTemplate.Infrastructure.Persistence;
using ApiTemplate.Infrastructure.Repositories.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(DatabaseConnectionString.Resolve(configuration)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        return services;
    }
}
