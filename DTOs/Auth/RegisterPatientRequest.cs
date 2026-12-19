namespace EyeCare.Api.DTOs.Auth;

public sealed record RegisterPatientRequest(
    string Email,
    string Password,
    string Phone,
    string FullName,
    string Gender,
    DateOnly BirthDate,
    string Address,
    string? MedicalNotes = null);