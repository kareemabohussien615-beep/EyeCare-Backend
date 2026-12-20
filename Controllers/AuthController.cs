using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Auth;
using EyeCare.Api.Services.Auth;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EyeCare.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private const string RegistrationMessage = "Registration successful. Please verify your email";

    private readonly IAuthService _authService;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IRegistrationService _registrationService;
    private readonly IPasswordService _passwordService;
    private readonly ICurrentUserService _currentUser;

    public AuthController(
        IAuthService authService,
        IEmailVerificationService emailVerificationService,
        IRegistrationService registrationService,
        IPasswordService passwordService,
        ICurrentUserService currentUser)
    {
        _authService = authService;
        _emailVerificationService = emailVerificationService;
        _registrationService = registrationService;
        _passwordService = passwordService;
        _currentUser = currentUser;
    }

    [HttpPost("register/patient")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterPatient(RegisterPatientRequest request, CancellationToken cancellationToken)
    {
        var result = await _registrationService.RegisterPatientAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<RegistrationResponse>.Ok(result, RegistrationMessage));
    }

    [HttpPost("register/doctor")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterDoctor(RegisterDoctorRequest request, CancellationToken cancellationToken)
    {
        var result = await _registrationService.RegisterDoctorAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<RegistrationResponse>.Ok(result, RegistrationMessage));
    }

    [HttpPost("register/pharmacist")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterPharmacist(RegisterPharmacistRequest request, CancellationToken cancellationToken)
    {
        var result = await _registrationService.RegisterPharmacistAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<RegistrationResponse>.Ok(result, RegistrationMessage));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        return Ok(ApiResponse<AuthResponse>.Ok(result, "Login successful"));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.RefreshAsync(request, cancellationToken);
        return Ok(ApiResponse<AuthResponse>.Ok(result, "Token refreshed"));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        await _authService.LogoutAsync(request, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Logout successful"));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var result = await _authService.GetCurrentUserAsync(_currentUser.UserId, cancellationToken);
        return Ok(ApiResponse<UserDto>.Ok(result));
    }

    [HttpPost("verify-email")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        await _emailVerificationService.VerifyAsync(request.Token, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Email verified successfully"));
    }

    [HttpPost("resend-verification")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> ResendVerification(ResendVerificationRequest request, CancellationToken cancellationToken)
    {
        await _emailVerificationService.ResendAsync(request.Email, cancellationToken);

        // Always the same answer, so nobody can find out which emails are registered.
        return Ok(ApiResponse<object?>.Ok(
            null,
            "If the account exists and is not verified, a new verification email has been sent."));
    }

    /// <summary>Email a password reset link. Always the same answer, whether the email exists or not.</summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        await _passwordService.ForgotAsync(request, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "If the email exists, a reset link has been sent."));
    }

    /// <summary>Choose a new password with the token from the email.</summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        await _passwordService.ResetAsync(request, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Password reset. Please log in with the new password."));
    }

    /// <summary>Change the signed-in user's password. Every device must log in again.</summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await _passwordService.ChangeAsync(_currentUser.UserId, request, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Password changed. Please log in again."));
    }
}
