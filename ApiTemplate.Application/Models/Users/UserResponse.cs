using ApiTemplate.Domain.Identity;

namespace ApiTemplate.Application.Models.Users;

public sealed record UserResponse(
    long Id,
    string Username,
    AccessLevel AccessLevel,
    bool IsActive,
    DateTime CreatedAtUtc);
