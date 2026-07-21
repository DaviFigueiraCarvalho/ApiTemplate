using ApiTemplate.Domain.Identity;
using Microsoft.AspNetCore.Authorization;

namespace ApiTemplate.Api.Authorization;

public sealed record MinimumAccessLevelRequirement(AccessLevel MinimumAccessLevel)
    : IAuthorizationRequirement;

public sealed class MinimumAccessLevelHandler
    : AuthorizationHandler<MinimumAccessLevelRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumAccessLevelRequirement requirement)
    {
        var value = context.User.FindFirst("access_level")?.Value;
        if (int.TryParse(value, out var numericAccessLevel)
            && Enum.IsDefined(typeof(AccessLevel), numericAccessLevel)
            && numericAccessLevel >= (int)requirement.MinimumAccessLevel)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
