namespace EyeCare.Api.Common.Constants;

/// <summary>
/// Values stored in <see cref="Models.User.Role"/>. The database check
/// constraint CK_Users_Role is generated from these values.
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";

    public const string Doctor = "Doctor";

    public const string Patient = "Patient";

    public const string Pharmacist = "Pharmacist";
}
