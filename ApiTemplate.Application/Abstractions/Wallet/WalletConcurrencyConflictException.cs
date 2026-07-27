namespace ApiTemplate.Application.Abstractions.Wallet;

public sealed class WalletConcurrencyConflictException(string message, Exception innerException)
    : Exception(message, innerException);
