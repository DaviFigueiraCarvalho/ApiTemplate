using ApiTemplate.Application.Abstractions.Wallet;
using ApiTemplate.Domain.Wallet;
using ApiTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Infrastructure.Repositories.Wallet;

public sealed class WalletRepository(AppDbContext context) : IWalletRepository
{
    public async Task<WalletAccount> GetOrCreateByUserIdAsync(
        long userId, CancellationToken cancellationToken = default)
    {
        var existing = await context.WalletAccounts
            .FirstOrDefaultAsync(account => account.UserId == userId, cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var account = new WalletAccount(userId);
        await context.WalletAccounts.AddAsync(account, cancellationToken);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return account;
        }
        catch (DbUpdateException)
        {
            // Another request created this user's wallet concurrently (unique index on UserId).
            context.ChangeTracker.Clear();
            return await context.WalletAccounts
                .FirstAsync(account => account.UserId == userId, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<WalletTransaction>> GetTransactionsPageAsync(
        long walletAccountId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default) =>
        await context.WalletTransactions
            .AsNoTracking()
            .Where(transaction => transaction.WalletAccountId == walletAccountId)
            .OrderByDescending(transaction => transaction.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task AddTransactionAsync(
        WalletTransaction transaction, CancellationToken cancellationToken = default) =>
        await context.WalletTransactions.AddAsync(transaction, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new WalletConcurrencyConflictException(
                "The wallet balance changed concurrently.", exception);
        }
    }

    public void DiscardTrackedChanges() => context.ChangeTracker.Clear();
}
