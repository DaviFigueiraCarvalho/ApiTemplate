using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Application.Models.Auth;
using ApiTemplate.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace ApiTemplate.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await users.GetByUsernameAsync(request.Username, cancellationToken);

        if (user is null
            || !user.IsActive
            || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid credentials."
            });
        }

        var token = tokenService.CreateAccessToken(user);
        return Ok(new LoginResponse(
            user.Id,
            user.Username,
            user.AccessLevel,
            token.AccessToken,
            "Bearer",
            token.ExpiresAtUtc));
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK)]
    public ActionResult<CurrentUserResponse> Me()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var username = User.FindFirstValue(ClaimTypes.Name);
        var accessLevelValue = User.FindFirstValue("access_level");

        if (!long.TryParse(userIdValue, out var userId)
            || string.IsNullOrWhiteSpace(username)
            || !int.TryParse(accessLevelValue, out var numericAccessLevel)
            || !Enum.IsDefined(typeof(AccessLevel), numericAccessLevel))
        {
            return Unauthorized();
        }

        return Ok(new CurrentUserResponse(
            userId,
            username,
            (AccessLevel)numericAccessLevel));
    }
}
