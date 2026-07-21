using ApiTemplate.Domain.Identity;

namespace ApiTemplate.Application.Models.Auth;

public sealed record LoginResponse(
    long UserId,
    string Username,
    AccessLevel AccessLevel,
    string AccessToken,
    string TokenType,
    DateTime ExpiresAtUtc);

public sealed record TokenResult(string AccessToken, DateTime ExpiresAtUtc);
