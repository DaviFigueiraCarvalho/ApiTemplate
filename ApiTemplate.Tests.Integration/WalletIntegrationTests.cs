using System.Net;
using System.Net.Http.Json;
using ApiTemplate.Application.Abstractions.Wallet;
using ApiTemplate.Application.Models.Wallet;
using ApiTemplate.Domain.Wallet;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.Tests.Integration;

public sealed class WalletIntegrationTests(CustomWebApplicationFactory factory)
    : IntegrationTest(factory)
{
    [Fact]
    public async Task WalletEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("/api/v1/wallet/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetBalance_ForNewUser_DefaultsToZero()
    {
        await RegisterAndAuthenticateAsync($"wallet-zero-{Guid.NewGuid():N}");

        var balance = await Client.GetFromJsonAsync<WalletBalanceResponse>("/api/v1/wallet/me", JsonOptions);

        Assert.NotNull(balance);
        Assert.Equal(0m, balance.Balance);
    }

    [Fact]
    public async Task Credit_IncreasesBalance_AndAppearsInTransactionHistory()
    {
        var userId = await RegisterAndAuthenticateAsync($"wallet-credit-{Guid.NewGuid():N}");

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var wallet = scope.ServiceProvider.GetRequiredService<IWalletService>();
            await wallet.CreditAsync(userId, 50m, WalletTransactionType.MissionReward, referenceId: "mission-1");
        }

        var balance = await Client.GetFromJsonAsync<WalletBalanceResponse>("/api/v1/wallet/me", JsonOptions);
        Assert.NotNull(balance);
        Assert.Equal(50m, balance.Balance);

        var transactions = await Client.GetFromJsonAsync<IReadOnlyList<TransactionResponse>>(
            "/api/v1/wallet/me/transactions", JsonOptions);

        Assert.NotNull(transactions);
        Assert.Contains(transactions, transaction =>
            transaction.ReferenceId == "mission-1" && transaction.SignedAmount == 50m);
    }

    [Fact]
    public async Task Debit_BeyondBalance_ThrowsInsufficientBalance()
    {
        var userId = await RegisterAndAuthenticateAsync($"wallet-debit-{Guid.NewGuid():N}");

        await using var scope = Factory.Services.CreateAsyncScope();
        var wallet = scope.ServiceProvider.GetRequiredService<IWalletService>();

        await Assert.ThrowsAsync<InsufficientBalanceException>(() =>
            wallet.DebitAsync(userId, 999_999m, WalletTransactionType.BetPlaced));
    }
}
