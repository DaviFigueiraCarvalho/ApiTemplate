using ApiTemplate.Api.Authorization;
using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Application.Models.Users;
using ApiTemplate.Domain.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[RequireAccessLevel(AccessLevel.Administrator)]
public sealed class UsersController(
    IUserRepository users,
    IPasswordHasher passwordHasher) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetPage(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var result = await users.GetPageAsync(page, pageSize, cancellationToken);
        return Ok(result.Select(ToResponse));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    [HttpPost]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Create(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        if (await users.UsernameExistsAsync(request.Username, cancellationToken))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Username already exists."
            });
        }

        var user = new User(
            request.Username,
            passwordHasher.Hash(request.Password),
            request.AccessLevel);

        await users.AddAsync(user, cancellationToken);
        await users.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToResponse(user));
    }

    private static UserResponse ToResponse(User user) =>
        new(user.Id, user.Username, user.AccessLevel, user.IsActive, user.CreatedAtUtc);
}
