using System.Security.Claims;
using EyeCare.Api.Common.Exceptions;

namespace EyeCare.Api.Services.Security;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public int UserId => GetInt("sub");

    public string Role => User?.FindFirst("role")?.Value ?? throw new UnauthorizedException();

    public int ProfileId => GetInt("profileId");

    private int GetInt(string claim) =>
        int.TryParse(User?.FindFirst(claim)?.Value, out var value) ? value : throw new UnauthorizedException();
}
