using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Appointments;

namespace EyeCare.Api.Services.Appointments;

/// <summary>
/// "Own" appointments are the patient's or the doctor's bookings, depending on the role.
/// profileId is the matching PatientId or DoctorId.
/// </summary>
public interface IAppointmentService
{
    Task<AppointmentDto> BookAsync(int patientId, BookAppointmentRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<AppointmentDto>> GetOwnAsync(string role, int profileId, AppointmentListRequest request, CancellationToken cancellationToken = default);

    Task<AppointmentDto> GetOwnByIdAsync(string role, int profileId, int appointmentId, CancellationToken cancellationToken = default);

    Task<AppointmentDto> CancelAsync(string role, int profileId, int appointmentId, CancellationToken cancellationToken = default);

    Task<AppointmentDto> UpdateStatusAsync(int doctorId, int appointmentId, string status, CancellationToken cancellationToken = default);
}
