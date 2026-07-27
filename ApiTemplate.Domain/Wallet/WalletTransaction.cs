using ApiTemplate.Domain.Common;

namespace ApiTemplate.Domain.Wallet;

public sealed class WalletTransaction : Entity
{
    private WalletTransaction()
    {
    }

    public WalletTransaction(
        long walletAccountId,
        WalletTransactionType type,
        decimal signedAmount,
        decimal balanceAfter,
        string? referenceId = null,
        string? description = null)
    {
        if (signedAmount == 0)
        {
            throw new ArgumentException("Transaction amount must not be zero.", nameof(signedAmount));
        }

        WalletAccountId = walletAccountId;
        Type = type;
        SignedAmount = signedAmount;
        BalanceAfter = balanceAfter;
        ReferenceId = referenceId;
        Description = description;
    }

    public long WalletAccountId { get; private set; }
    public WalletTransactionType Type { get; private set; }
    public decimal SignedAmount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public string? ReferenceId { get; private set; }
    public string? Description { get; private set; }
}
