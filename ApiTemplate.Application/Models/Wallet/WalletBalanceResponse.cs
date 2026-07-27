namespace ApiTemplate.Application.Models.Wallet;

public sealed record WalletBalanceResponse(long UserId, decimal Balance, DateTime UpdatedAtUtc);
