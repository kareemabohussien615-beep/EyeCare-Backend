using EyeCare.Api.Authorization;
using EyeCare.Api.Common.Constants;
using Microsoft.AspNetCore.Authorization;

namespace EyeCare.Api.Extensions;

public static class AuthorizationExtensions
{
    /// <summary>
    /// Role and permission policies. Every endpoint needs a signed-in user
    /// unless it is marked [AllowAnonymous].
    /// </summary>
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(PolicyNames.PatientOnly, p => p.RequireRole(Roles.Patient))
            .AddPolicy(PolicyNames.DoctorOnly, p => p.RequireRole(Roles.Doctor))
            .AddPolicy(PolicyNames.VerifiedDoctor, WithApprovedDoctor(Roles.Doctor))
            .AddPolicy(PolicyNames.PharmacistOnly, p => p.RequireRole(Roles.Pharmacist))
            .AddPolicy(PolicyNames.AdminOnly, p => p.RequireRole(Roles.Admin))
            .AddPolicy(PolicyNames.PatientOrVerifiedDoctor, WithApprovedDoctor(Roles.Patient, Roles.Doctor))
            .AddPolicy(PolicyNames.AdminOrVerifiedDoctor, WithApprovedDoctor(Roles.Admin, Roles.Doctor))
            .AddPolicy(PolicyNames.CanManageUsers, AdminWith("canManageUsers"))
            .AddPolicy(PolicyNames.CanManageDoctors, AdminWith("canManageDoctors"))
            .AddPolicy(PolicyNames.CanManagePharmacies, AdminWith("canManagePharmacies"))
            .AddPolicy(PolicyNames.CanMonitorActivity, AdminWith("canMonitorActivity"));

        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationResultHandler>();

        return services;
    }

    private static Action<AuthorizationPolicyBuilder> WithApprovedDoctor(params string[] roles) =>
        policy => policy.RequireRole(roles).AddRequirements(new ApprovedDoctorRequirement());

    private static Action<AuthorizationPolicyBuilder> AdminWith(string permissionClaim) =>
        policy => policy.RequireRole(Roles.Admin).RequireClaim(permissionClaim, "true");
}
