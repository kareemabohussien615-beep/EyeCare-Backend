using EyeCare.Api.DTOs.Auth;

namespace EyeCare.Api.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);

    Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);

    Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
}