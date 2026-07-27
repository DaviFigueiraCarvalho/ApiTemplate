using ApiTemplate.Domain.Wallet;

namespace ApiTemplate.Application.Abstractions.Wallet;

public interface IWalletRepository
{
    Task<WalletAccount> GetOrCreateByUserIdAsync(long userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WalletTransaction>> GetTransactionsPageAsync(
        long walletAccountId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddTransactionAsync(WalletTransaction transaction, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    void DiscardTrackedChanges();
}
