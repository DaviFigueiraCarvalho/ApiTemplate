using ApiTemplate.Domain.Identity;

namespace ApiTemplate.Application.Models.Auth;

public sealed record CurrentUserResponse(long UserId, string Username, AccessLevel AccessLevel);
