using ApiTemplate.Domain.Wallet;

namespace ApiTemplate.Application.Models.Wallet;

public sealed record TransactionResponse(
    long Id,
    WalletTransactionType Type,
    decimal SignedAmount,
    decimal BalanceAfter,
    string? ReferenceId,
    string? Description,
    DateTime CreatedAtUtc);
