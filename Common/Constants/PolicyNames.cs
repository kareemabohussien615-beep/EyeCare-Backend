namespace EyeCare.Api.Common.Constants;

/// <summary>
/// Names of the authorization policies. Protect an endpoint with
/// <c>[Authorize(Policy = PolicyNames.VerifiedDoctor)]</c>.
/// </summary>
public static class PolicyNames
{
    public const string PatientOnly = "PatientOnly";

    /// <summary>Any doctor, approved or not. Only for a doctor's own profile; use <see cref="VerifiedDoctor"/> elsewhere.</summary>
    public const string DoctorOnly = "DoctorOnly";

    public const string VerifiedDoctor = "VerifiedDoctor";

    public const string PharmacistOnly = "PharmacistOnly";

    public const string AdminOnly = "AdminOnly";

    /// <summary>Endpoints shared by patients and approved doctors.</summary>
    public const string PatientOrVerifiedDoctor = "PatientOrVerifiedDoctor";

    /// <summary>Endpoints shared by admins and approved doctors.</summary>
    public const string AdminOrVerifiedDoctor = "AdminOrVerifiedDoctor";

    // Admin permissions, checked against the claims in the access token.
    public const string CanManageUsers = "CanManageUsers";

    public const string CanManageDoctors = "CanManageDoctors";

    public const string CanManagePharmacies = "CanManagePharmacies";

    public const string CanMonitorActivity = "CanMonitorActivity";
}
