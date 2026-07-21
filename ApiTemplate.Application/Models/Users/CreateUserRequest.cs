using ApiTemplate.Domain.Identity;
using System.ComponentModel.DataAnnotations;

namespace ApiTemplate.Application.Models.Users;

public sealed class CreateUserRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Username { get; init; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;

    public AccessLevel AccessLevel { get; init; } = AccessLevel.User;
}
