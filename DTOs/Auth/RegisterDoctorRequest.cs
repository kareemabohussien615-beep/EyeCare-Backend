namespace EyeCare.Api.DTOs.Auth;

public sealed record RegisterDoctorRequest(
    string Email,
    string Password,
    string Phone,
    string FullName,
    string LicenseNo,
    string City,
    decimal ConsultationFee,
    int SpecializationId,
    string? Bio = null);