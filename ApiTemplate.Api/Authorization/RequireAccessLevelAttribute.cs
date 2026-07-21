using ApiTemplate.Domain.Identity;
using Microsoft.AspNetCore.Authorization;

namespace ApiTemplate.Api.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireAccessLevelAttribute : AuthorizeAttribute
{
    public RequireAccessLevelAttribute(AccessLevel minimumAccessLevel)
        : base(BuildPolicyName(minimumAccessLevel))
    {
    }

    internal static string BuildPolicyName(AccessLevel accessLevel) =>
        $"MinimumAccessLevel:{accessLevel}";
}
