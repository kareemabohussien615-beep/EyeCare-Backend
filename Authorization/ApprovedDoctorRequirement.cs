using EyeCare.Api.Common.Constants;
using Microsoft.AspNetCore.Authorization;

namespace EyeCare.Api.Authorization;

/// <summary>
/// Blocks doctors an admin has not approved. Other roles pass, so a policy must also
/// say which roles it accepts.
/// </summary>
public sealed class ApprovedDoctorRequirement : AuthorizationHandler<ApprovedDoctorRequirement>, IAuthorizationRequirement
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, ApprovedDoctorRequirement requirement)
    {
        if (!context.User.IsInRole(Roles.Doctor) || context.User.HasClaim("isVerified", "true"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
