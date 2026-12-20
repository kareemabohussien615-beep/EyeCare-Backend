using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Admin;
using EyeCare.Api.DTOs.Reports;

namespace EyeCare.Api.Services.Reports;

/// <summary>
/// Read-only queries over the whole system. Where doctorId is accepted, null means an
/// admin who sees everyone and a value limits the result to that doctor's own patients.
/// </summary>
public interface IReportService
{
    Task<PagedResult<PatientWithDiseaseDto>> GetPatientsByDiseaseAsync(PatientsByDiseaseRequest request, int? doctorId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DiseaseCountDto>> GetDiseasesAsync(int? doctorId, CancellationToken cancellationToken = default);

    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);

    Task<AdminStatsDto> GetAdminStatsAsync(CancellationToken cancellationToken = default);

    Task<StatisticsDto> GetStatisticsAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<PatientSummaryDto>> GetPatientSummariesAsync(SearchRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<DoctorRankDto>> GetDoctorRankingAsync(PageRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SpecializationStatsDto>> GetSpecializationStatsAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<PharmacySalesDto>> GetPharmacySalesAsync(PageRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<TopMedicineDto>> GetTopMedicinesAsync(PageRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<UnreviewedResultDto>> GetUnreviewedResultsAsync(AiResultsRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<UserListItemDto>> GetUsersAsync(UserListRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<DoctorVerificationDto>> GetDoctorsByVerificationAsync(DoctorVerificationListRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<PharmacyVerificationDto>> GetPharmaciesByVerificationAsync(VerificationRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<ActivityDto>> GetActivityAsync(ActivityLogRequest request, CancellationToken cancellationToken = default);
}
