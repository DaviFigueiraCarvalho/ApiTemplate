using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Application.Abstractions.Wallet;
using ApiTemplate.Application.Options;
using ApiTemplate.Application.Services;
using ApiTemplate.Application.Services.Wallet;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => options.Key.Length >= 32, "Jwt:Key must contain at least 32 characters.")
            .Validate(options => options.ExpirationMinutes > 0, "Jwt:ExpirationMinutes must be greater than zero.")
            .ValidateOnStart();

        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<IWalletService, WalletService>();
        return services;
    }
}
