using System.Net;
using System.Net.Http.Json;

namespace ApiTemplate.Tests.Integration;

public sealed class RateLimitingIntegrationTests(CustomWebApplicationFactory factory)
    : IntegrationTest(factory)
{
    [Fact]
    public async Task Login_RateLimit_BlocksRepeatedAttempts()
    {
        var statuses = new List<HttpStatusCode>();

        for (var attempt = 0; attempt < 7; attempt++)
        {
            var response = await Client.PostAsJsonAsync("/api/v1/auth/login", new
            {
                username = "admin",
                password = "wrong-password"
            });
            statuses.Add(response.StatusCode);
        }

        Assert.Contains(HttpStatusCode.TooManyRequests, statuses);
    }
}
