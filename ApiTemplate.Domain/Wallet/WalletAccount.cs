using ApiTemplate.Domain.Common;

namespace ApiTemplate.Domain.Wallet;

public sealed class WalletAccount : Entity
{
    private WalletAccount()
    {
    }

    public WalletAccount(long userId)
    {
        UserId = userId;
        Balance = 0m;
    }

    public long UserId { get; private set; }
    public decimal Balance { get; private set; }

    public void Credit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Credit amount must be positive.");
        }

        Balance += amount;
        MarkAsUpdated();
    }

    public void Debit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Debit amount must be positive.");
        }

        if (amount > Balance)
        {
            throw new InsufficientBalanceException(Id, amount, Balance);
        }

        Balance -= amount;
        MarkAsUpdated();
    }
}
