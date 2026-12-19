namespace EyeCare.Api.DTOs.Auth;

/// <summary>
/// FullName is null for Pharmacist and Admin. VerificationStatus is only set for Doctor.
/// </summary>
public sealed record UserDto(
    int UserId,
    string Email,
    string Role,
    string Phone,
    string? FullName,
    int? ProfileId,
    bool IsEmailVerified,
    string? VerificationStatus);