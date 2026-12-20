using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Reports;
using EyeCare.Api.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

/// <summary>Read-only lists and numbers for the admin dashboard.</summary>
[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/v1/admin")]
public class AdminController(IReportService reports) : ControllerBase
{
    /// <summary>The numbers on the dashboard's first page.</summary>
    [HttpGet("dashboard")]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse<DashboardDto>.Ok(await reports.GetDashboardAsync(cancellationToken)));

    /// <summary>Numbers for charts: symptoms, diseases by age and gender, AI agreement, booking hours, sales by month and more.</summary>
    [HttpGet("statistics")]
    [ProducesResponseType<ApiResponse<StatisticsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Statistics(CancellationToken cancellationToken) =>
        Ok(ApiResponse<StatisticsDto>.Ok(await reports.GetStatisticsAsync(cancellationToken)));

    /// <summary>Every patient with the number of images, appointments, prescriptions, orders and symptom checks.</summary>
    [HttpGet("patients")]
    [ProducesResponseType<ApiResponse<PagedResult<PatientSummaryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Patients([FromQuery] SearchRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PatientSummaryDto>>.Ok(await reports.GetPatientSummariesAsync(request, cancellationToken)));

    /// <summary>Doctors with the most appointments first.</summary>
    [HttpGet("doctor-ranking")]
    [ProducesResponseType<ApiResponse<PagedResult<DoctorRankDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> DoctorRanking([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<DoctorRankDto>>.Ok(await reports.GetDoctorRankingAsync(request, cancellationToken)));

    /// <summary>Number of doctors and average fee per specialization.</summary>
    [HttpGet("specialization-stats")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SpecializationStatsDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SpecializationStats(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyList<SpecializationStatsDto>>.Ok(await reports.GetSpecializationStatsAsync(cancellationToken)));

    /// <summary>Orders and revenue per pharmacy.</summary>
    [HttpGet("pharmacy-sales")]
    [ProducesResponseType<ApiResponse<PagedResult<PharmacySalesDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> PharmacySales([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PharmacySalesDto>>.Ok(await reports.GetPharmacySalesAsync(request, cancellationToken)));

    /// <summary>Best-selling medicines.</summary>
    [HttpGet("top-medicines")]
    [ProducesResponseType<ApiResponse<PagedResult<TopMedicineDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TopMedicines([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<TopMedicineDto>>.Ok(await reports.GetTopMedicinesAsync(request, cancellationToken)));

    /// <summary>AI results no doctor has reviewed, least certain first.</summary>
    [HttpGet("unreviewed-results")]
    [ProducesResponseType<ApiResponse<PagedResult<UnreviewedResultDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UnreviewedResults([FromQuery] AiResultsRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<UnreviewedResultDto>>.Ok(await reports.GetUnreviewedResultsAsync(request, cancellationToken)));

    /// <summary>Accounts, filtered by role, isActive, isEmailVerified or part of the email.</summary>
    [HttpGet("users")]
    [Authorize(Policy = Policies.ManageUsers)]
    [ProducesResponseType<ApiResponse<PagedResult<UserListItemDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Users([FromQuery] UserListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<UserListItemDto>>.Ok(await reports.GetUsersAsync(request, cancellationToken)));

    /// <summary>Doctors by verification status. The default is Pending.</summary>
    [HttpGet("doctors")]
    [Authorize(Policy = Policies.ManageDoctors)]
    [ProducesResponseType<ApiResponse<PagedResult<DoctorVerificationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Doctors([FromQuery] VerificationRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<DoctorVerificationDto>>.Ok(await reports.GetDoctorsByVerificationAsync(request, cancellationToken)));

    /// <summary>Pharmacies by verification status. The default is Pending.</summary>
    [HttpGet("pharmacies")]
    [Authorize(Policy = Policies.ManagePharmacies)]
    [ProducesResponseType<ApiResponse<PagedResult<PharmacyVerificationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Pharmacies([FromQuery] VerificationRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PharmacyVerificationDto>>.Ok(await reports.GetPharmaciesByVerificationAsync(request, cancellationToken)));

    /// <summary>Who did what and when, newest first.</summary>
    [HttpGet("activity")]
    [Authorize(Policy = Policies.MonitorActivity)]
    [ProducesResponseType<ApiResponse<PagedResult<ActivityDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Activity([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<ActivityDto>>.Ok(await reports.GetActivityAsync(request, cancellationToken)));
}
