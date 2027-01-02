using Microsoft.AspNetCore.Authorization;

namespace VeterinaryClinicManagementSystem.Security;

public class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var hasPermission = context.User.Identity?.IsAuthenticated == true
            && context.User.Claims.Any(c =>
                c.Type == AppClaimTypes.Permission
                && c.Value == requirement.Permission);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
