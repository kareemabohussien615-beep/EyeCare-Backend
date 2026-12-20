namespace EyeCare.Api.Common.Constants;

/// <summary>Admin permissions, checked against the claims in the access token.</summary>
public static class Policies
{
    public const string ManageUsers = "ManageUsers";

    public const string ManageDoctors = "ManageDoctors";

    public const string ManagePharmacies = "ManagePharmacies";

    public const string MonitorActivity = "MonitorActivity";
}
