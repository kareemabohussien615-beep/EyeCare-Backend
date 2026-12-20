namespace EyeCare.Api.Common.Constants;

/// <summary>Values written to ActivityLog.Action.</summary>
public static class ActivityActions
{
    public const string UserRegistered = "USER_REGISTERED";
    public const string UserLogin = "USER_LOGIN";
    public const string UserLogout = "USER_LOGOUT";
    public const string EmailVerified = "EMAIL_VERIFIED";
    public const string PasswordReset = "PASSWORD_RESET";
    public const string PasswordChanged = "PASSWORD_CHANGED";
    public const string DoctorVerified = "DOCTOR_VERIFIED";
    public const string DoctorRejected = "DOCTOR_REJECTED";
    public const string DoctorSetPending = "DOCTOR_SET_PENDING";
    public const string UserStatusChanged = "USER_STATUS_CHANGED";
    public const string PharmacyVerified = "PHARMACY_VERIFIED";
    public const string PharmacyRejected = "PHARMACY_REJECTED";
    public const string PharmacySetPending = "PHARMACY_SET_PENDING";
}
