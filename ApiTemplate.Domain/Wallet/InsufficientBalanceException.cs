namespace ApiTemplate.Domain.Wallet;

public sealed class InsufficientBalanceException(
    long walletAccountId,
    decimal requestedAmount,
    decimal availableBalance)
    : InvalidOperationException(
        $"Wallet account {walletAccountId} has insufficient balance: " +
        $"requested {requestedAmount}, available {availableBalance}.")
{
    public long WalletAccountId { get; } = walletAccountId;
    public decimal RequestedAmount { get; } = requestedAmount;
    public decimal AvailableBalance { get; } = availableBalance;
}
