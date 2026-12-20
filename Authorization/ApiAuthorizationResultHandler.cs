using EyeCare.Api.Common.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace EyeCare.Api.Authorization;

/// <summary>
/// Returns 403 DOCTOR_NOT_VERIFIED when the only problem is that the doctor is not approved yet.
/// Every other failure keeps the standard 401 / 403 responses of AddJwtAuthentication.
/// </summary>
public sealed class ApiAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _default = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        // The fallback policy also runs for unknown routes. Let them reach the normal 404.
        if (context.GetEndpoint() is null)
        {
            await next(context);
            return;
        }

        if (authorizeResult.Forbidden && IsOnlyMissingApproval(authorizeResult.AuthorizationFailure))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(
                "DOCTOR_NOT_VERIFIED",
                "An admin must approve your account first."));
            return;
        }

        await _default.HandleAsync(next, context, policy, authorizeResult);
    }

    private static bool IsOnlyMissingApproval(AuthorizationFailure? failure)
    {
        var failed = failure?.FailedRequirements.ToList() ?? [];
        return failed.Count > 0 && failed.TrueForAll(r => r is ApprovedDoctorRequirement);
    }
}
