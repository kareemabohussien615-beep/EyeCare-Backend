namespace EyeCare.Api.Common.Constants;

/// <summary>
/// Application roles. Values must match the CK_Users_Role check constraint on Users.
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Patient = "Patient";
    public const string Pharmacist = "Pharmacist";
}
