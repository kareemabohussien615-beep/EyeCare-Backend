using EyeCare.Api.DTOs.Admin;

namespace EyeCare.Api.Services.Administration;

/// <summary>Admin decisions. The lists and numbers are in IReportService.</summary>
public interface IAdminService
{
    Task<DoctorDetailsDto> GetDoctorAsync(int doctorId, CancellationToken cancellationToken = default);

    /// <summary>Approves or rejects a doctor, and notifies the doctor.</summary>
    Task SetDoctorVerificationAsync(int adminUserId, int doctorId, UpdateDoctorVerificationRequest request, CancellationToken cancellationToken = default);

    /// <summary>Enables or disables an account. Disabling also ends its sessions.</summary>
    Task SetUserStatusAsync(int adminUserId, int userId, bool isActive, CancellationToken cancellationToken = default);

    Task SetPharmacyVerificationAsync(int adminUserId, int pharmacyId, string status, CancellationToken cancellationToken = default);
}
