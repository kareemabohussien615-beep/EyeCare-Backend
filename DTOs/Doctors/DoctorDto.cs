namespace EyeCare.Api.DTOs.Doctors;

/// <summary>
/// Public doctor data. Email, phone and license number are deliberately left out.
/// </summary>
public sealed record DoctorDto(
    int DoctorId,
    string FullName,
    string City,
    decimal ConsultationFee,
    string? Bio,
    int SpecializationId,
    string SpecializationName);
