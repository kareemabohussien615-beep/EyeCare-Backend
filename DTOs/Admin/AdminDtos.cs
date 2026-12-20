namespace EyeCare.Api.DTOs.Admin;

public sealed record DoctorDetailsDto(
    int DoctorId, int UserId, string FullName, string Email, string Phone, string LicenseNo, string City,
    string Specialization, string VerificationStatus, DateTime CreatedAt, decimal ConsultationFee, string? Bio);

/// <param name="Status">Verified, Rejected or Pending.</param>
/// <param name="Reason">Optional. Sent to the doctor when the status is Rejected.</param>
public sealed record UpdateDoctorVerificationRequest(string Status, string? Reason);

/// <param name="Status">Verified, Rejected or Pending.</param>
public sealed record UpdatePharmacyVerificationRequest(string Status);

/// <param name="IsActive">Required, so that an empty body cannot disable an account.</param>
public sealed record UpdateUserStatusRequest(bool? IsActive);

/// <summary>Patients and doctors only; admins and pharmacists are not counted.</summary>
public sealed record AdminStatsDto(int TotalUsers, int Patients, DoctorStatsDto Doctors);

public sealed record DoctorStatsDto(int Total, int Pending, int Verified, int Rejected);
