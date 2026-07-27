using ApiTemplate.Application.Models.Wallet;
using ApiTemplate.Domain.Wallet;

namespace ApiTemplate.Application.Abstractions.Wallet;

public interface IWalletService
{
    Task<WalletBalanceResponse> GetBalanceAsync(long userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TransactionResponse>> GetTransactionsAsync(
        long userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<WalletBalanceResponse> CreditAsync(
        long userId,
        decimal amount,
        WalletTransactionType type,
        string? referenceId = null,
        string? description = null,
        CancellationToken cancellationToken = default);

    Task<WalletBalanceResponse> DebitAsync(
        long userId,
        decimal amount,
        WalletTransactionType type,
        string? referenceId = null,
        string? description = null,
        CancellationToken cancellationToken = default);
}
