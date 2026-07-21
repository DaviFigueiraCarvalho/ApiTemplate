using System.Net;
using System.Net.Http.Json;
using ApiTemplate.Application.Models.Users;
using ApiTemplate.Domain.Identity;

namespace ApiTemplate.Tests.Integration;

public sealed class UserManagementIntegrationTests(CustomWebApplicationFactory factory)
    : IntegrationTest(factory)
{
    [Fact]
    public async Task Administrator_CanCreateUser_WithoutExposingPasswordHash()
    {
        await AuthenticateAsAdministratorAsync();

        var createResponse = await Client.PostAsJsonAsync("/api/v1/users", new
        {
            username = "new-user",
            password = "UserPassword123!",
            accessLevel = AccessLevel.User
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var rawBody = await createResponse.Content.ReadAsStringAsync();
        Assert.DoesNotContain("password", rawBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("hash", rawBody, StringComparison.OrdinalIgnoreCase);

        var user = await createResponse.Content.ReadFromJsonAsync<UserResponse>(JsonOptions);
        Assert.NotNull(user);
        Assert.Equal("new-user", user.Username);
    }

    [Fact]
    public async Task UsersEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
