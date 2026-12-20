using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Records;

namespace EyeCare.Api.Services.Records;

/// <summary>What a signed-in user may read about themselves or their own cases.</summary>
public interface IRecordService
{
    Task<PagedResult<SymptomCheckDto>> GetSymptomChecksAsync(int patientId, PageRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<EyeResultDto>> GetResultsAsync(int patientId, PageRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<PrescriptionDto>> GetPatientPrescriptionsAsync(int patientId, PageRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<PrescriptionDto>> GetDoctorPrescriptionsAsync(int doctorId, PageRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<DoctorCaseDto>> GetDoctorCasesAsync(int doctorId, CaseListRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<NotificationDto>> GetNotificationsAsync(int userId, NotificationListRequest request, CancellationToken cancellationToken = default);

    Task<UnreadCountDto> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default);
}
