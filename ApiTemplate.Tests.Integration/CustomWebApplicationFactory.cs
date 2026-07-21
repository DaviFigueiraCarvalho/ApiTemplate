using ApiTemplate.Infrastructure.Persistence;
using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Domain.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;

namespace ApiTemplate.Tests.Integration;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=unused;Database=unused;Username=unused;Password=unused",
                ["Database:ApplyMigrationsOnStartup"] = "false",
                ["Jwt:Key"] = "integration-tests-only-signing-key-32-characters-minimum",
                ["Jwt:Issuer"] = "ApiTemplate.Tests",
                ["Jwt:Audience"] = "ApiTemplate.Tests.Client",
                ["RateLimiting:LoginPermitLimit"] = "3"
            });
        });

        builder.ConfigureServices(services =>
        {
            var databaseName = $"api-template-tests-{Guid.NewGuid()}";
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));
            services.AddHostedService<TestDatabaseSeeder>();
        });
    }
}

internal sealed class TestDatabaseSeeder(IServiceProvider services) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        if (await users.UsernameExistsAsync("admin", cancellationToken))
        {
            return;
        }

        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await users.AddAsync(
            new User(
                "admin",
                passwordHasher.Hash("AdminPassword123!"),
                AccessLevel.Administrator),
            cancellationToken);
        await users.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
