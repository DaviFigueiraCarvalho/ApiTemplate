using ApiTemplate.Application.Models.Auth;
using ApiTemplate.Domain.Identity;

namespace ApiTemplate.Application.Abstractions.Identity;

public interface ITokenService
{
    TokenResult CreateAccessToken(User user);
}
