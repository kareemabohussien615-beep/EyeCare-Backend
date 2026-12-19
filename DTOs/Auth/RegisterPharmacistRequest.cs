namespace EyeCare.Api.DTOs.Auth;

public sealed record RegisterPharmacistRequest(
    string Email,
    string Password,
    string Phone,
    int PharmacyId,
    string LicenseNo,
    DateOnly HireDate);