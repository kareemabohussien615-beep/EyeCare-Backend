using System.Security.Claims;
using EyeCare.Api.Common.Exceptions;

namespace EyeCare.Api.Common.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>PatientId, DoctorId, PharmacistId or AdminId of the signed-in user, depending on the role.</summary>
    public static int GetProfileId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst("profileId")?.Value, out var profileId)
            ? profileId
            : throw new UnauthorizedException();

    public static int GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst("sub")?.Value, out var userId)
            ? userId
            : throw new UnauthorizedException();
}
