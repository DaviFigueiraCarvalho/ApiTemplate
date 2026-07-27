using ApiTemplate.Application.Abstractions.Wallet;
using ApiTemplate.Application.Models.Wallet;
using ApiTemplate.Domain.Wallet;

namespace ApiTemplate.Application.Services.Wallet;

public sealed class WalletService(IWalletRepository wallets) : IWalletService
{
    private const int MaxConcurrencyAttempts = 3;

    public async Task<WalletBalanceResponse> GetBalanceAsync(
        long userId, CancellationToken cancellationToken = default)
    {
        var account = await wallets.GetOrCreateByUserIdAsync(userId, cancellationToken);
        return ToBalanceResponse(account);
    }

    public async Task<IReadOnlyList<TransactionResponse>> GetTransactionsAsync(
        long userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var account = await wallets.GetOrCreateByUserIdAsync(userId, cancellationToken);
        var transactions = await wallets.GetTransactionsPageAsync(account.Id, page, pageSize, cancellationToken);
        return transactions.Select(ToTransactionResponse).ToList();
    }

    public Task<WalletBalanceResponse> CreditAsync(
        long userId,
        decimal amount,
        WalletTransactionType type,
        string? referenceId = null,
        string? description = null,
        CancellationToken cancellationToken = default) =>
        ApplyAsync(userId, amount, type, referenceId, description, isCredit: true, cancellationToken);

    public Task<WalletBalanceResponse> DebitAsync(
        long userId,
        decimal amount,
        WalletTransactionType type,
        string? referenceId = null,
        string? description = null,
        CancellationToken cancellationToken = default) =>
        ApplyAsync(userId, amount, type, referenceId, description, isCredit: false, cancellationToken);

    private async Task<WalletBalanceResponse> ApplyAsync(
        long userId,
        decimal amount,
        WalletTransactionType type,
        string? referenceId,
        string? description,
        bool isCredit,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            var account = await wallets.GetOrCreateByUserIdAsync(userId, cancellationToken);

            if (isCredit)
            {
                account.Credit(amount);
            }
            else
            {
                account.Debit(amount);
            }

            var signedAmount = isCredit ? amount : -amount;
            var transaction = new WalletTransaction(
                account.Id, type, signedAmount, account.Balance, referenceId, description);
            await wallets.AddTransactionAsync(transaction, cancellationToken);

            try
            {
                await wallets.SaveChangesAsync(cancellationToken);
                return ToBalanceResponse(account);
            }
            catch (WalletConcurrencyConflictException) when (attempt < MaxConcurrencyAttempts)
            {
                wallets.DiscardTrackedChanges();
            }
        }
    }

    private static WalletBalanceResponse ToBalanceResponse(WalletAccount account) =>
        new(account.UserId, account.Balance, account.UpdatedAtUtc);

    private static TransactionResponse ToTransactionResponse(WalletTransaction transaction) =>
        new(
            transaction.Id,
            transaction.Type,
            transaction.SignedAmount,
            transaction.BalanceAfter,
            transaction.ReferenceId,
            transaction.Description,
            transaction.CreatedAtUtc);
}
