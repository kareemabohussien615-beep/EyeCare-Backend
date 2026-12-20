namespace EyeCare.Api.Services.Security;

/// <summary>
/// Who is calling, read from the access token. Use this instead of HttpContext.User.
/// UserId, Role and ProfileId throw 401 when nobody is signed in.
/// </summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }

    int UserId { get; }

    string Role { get; }

    /// <summary>
    /// PatientId, DoctorId, PharmacistId or AdminId, depending on the role. Filter by it
    /// so that users only reach their own records.
    /// </summary>
    int ProfileId { get; }
}
