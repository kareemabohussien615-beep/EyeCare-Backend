using EyeCare.Api.Common.Constants;
using Microsoft.AspNetCore.Authorization;

namespace EyeCare.Api.Extensions;

public static class AuthorizationExtensions
{
    /// <summary>
    /// A1 (Asmaa) owns this method: role and permission policies go here.
    /// The base registration below keeps UseAuthorization() valid in the pipeline.
    /// </summary>
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.ManageUsers, AdminWith("canManageUsers"));
            options.AddPolicy(Policies.ManageDoctors, AdminWith("canManageDoctors"));
            options.AddPolicy(Policies.ManagePharmacies, AdminWith("canManagePharmacies"));
            options.AddPolicy(Policies.MonitorActivity, AdminWith("canMonitorActivity"));
        });

        // A1 - Asmaa: policies (DoctorOnly, PatientOnly, PharmacistOnly, verified-only, ...) go here.

        return services;
    }

    private static Action<AuthorizationPolicyBuilder> AdminWith(string permissionClaim) =>
        policy => policy.RequireRole(Roles.Admin).RequireClaim(permissionClaim, "true");
}
