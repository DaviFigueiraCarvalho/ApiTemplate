using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ApiTemplate.Application.Models.Auth;
using ApiTemplate.Application.Models.Users;
using ApiTemplate.Domain.Identity;

namespace ApiTemplate.Tests.Integration;

public abstract class IntegrationTest(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    protected static JsonSerializerOptions JsonOptions { get; } = CreateJsonOptions();
    protected CustomWebApplicationFactory Factory { get; } = factory;
    protected HttpClient Client { get; } = factory.CreateClient();

    protected async Task AuthenticateAsAdministratorAsync()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            username = "admin",
            password = "AdminPassword123!"
        });

        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        Assert.NotNull(login);

        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(login.TokenType, login.AccessToken);
    }

    // Uses a fresh user instead of "admin" so tests don't share mutable state (e.g. wallet balance).
    protected async Task<long> RegisterAndAuthenticateAsync(
        string username,
        string password = "TestUserPass123!")
    {
        await AuthenticateAsAdministratorAsync();

        var createResponse = await Client.PostAsJsonAsync("/api/v1/users", new
        {
            username,
            password,
            accessLevel = AccessLevel.User
        });
        createResponse.EnsureSuccessStatusCode();
        var user = await createResponse.Content.ReadFromJsonAsync<UserResponse>(JsonOptions);
        Assert.NotNull(user);

        var loginResponse = await Client.PostAsJsonAsync("/api/v1/auth/login", new { username, password });
        loginResponse.EnsureSuccessStatusCode();
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        Assert.NotNull(login);

        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(login.TokenType, login.AccessToken);

        return user.Id;
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
