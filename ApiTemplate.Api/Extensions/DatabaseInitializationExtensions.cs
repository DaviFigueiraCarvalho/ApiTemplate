using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Domain.Identity;
using ApiTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Api.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var database = services.GetRequiredService<AppDbContext>();

        if (app.Environment.IsEnvironment("Testing"))
        {
            await database.Database.EnsureCreatedAsync();
        }
        else if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            await database.Database.MigrateAsync();
        }

        if (!app.Configuration.GetValue<bool>("BootstrapAdmin:Enabled"))
        {
            return;
        }

        var username = app.Configuration["BootstrapAdmin:Username"];
        var password = app.Configuration["BootstrapAdmin:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin is enabled, but Username or Password is missing.");
        }

        var users = services.GetRequiredService<IUserRepository>();
        if (await users.UsernameExistsAsync(username))
        {
            return;
        }

        var passwordHasher = services.GetRequiredService<IPasswordHasher>();
        var administrator = new User(
            username,
            passwordHasher.Hash(password),
            AccessLevel.Administrator);

        await users.AddAsync(administrator);
        await users.SaveChangesAsync();

        services
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitialization")
            .LogInformation("Bootstrap administrator '{Username}' was created.", administrator.Username);
    }
}
