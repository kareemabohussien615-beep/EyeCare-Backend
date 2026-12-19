namespace EyeCare.Api.DTOs.Auth;

public sealed record RegistrationResponse(
    int UserId,
    string Email,
    string Role,
    string Status);