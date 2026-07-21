using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ApiTemplate.Application.Models.Auth;
using ApiTemplate.Domain.Identity;
using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.Tests.Integration;

public sealed class AuthIntegrationTests(CustomWebApplicationFactory factory)
    : IntegrationTest(factory)
{
    [Fact]
    public async Task TestAdministrator_IsReadyForAuthentication()
    {
        _ = Client;
        await using var scope = Factory.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var user = database.Users.Single(user => user.Username == "admin");

        Assert.True(passwordHasher.Verify("AdminPassword123!", user.PasswordHash));
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsJwt()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            username = "admin",
            password = "AdminPassword123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.Equal("Bearer", body.TokenType);
        Assert.Equal(AccessLevel.Administrator, body.AccessLevel);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            username = "admin",
            password = "wrong-password"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithInvalidToken_ReturnsUnauthorized()
    {
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "not-a-valid-token");

        var response = await Client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

}
