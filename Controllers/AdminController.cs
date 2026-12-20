using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Admin;
using EyeCare.Api.DTOs.Reports;
using EyeCare.Api.Services.Administration;
using EyeCare.Api.Services.Reports;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

/// <summary>Lists, numbers and decisions for the admin dashboard.</summary>
[ApiController]
[Authorize(Policy = PolicyNames.AdminOnly)]
[Route("api/v1/admin")]
public class AdminController(
    IReportService reports,
    IAdminService admin,
    ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Number of patients, and of doctors per verification status.</summary>
    [HttpGet("stats")]
    [ProducesResponseType<ApiResponse<AdminStatsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Stats(CancellationToken cancellationToken) =>
        Ok(ApiResponse<AdminStatsDto>.Ok(await reports.GetAdminStatsAsync(cancellationToken), "OK"));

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

    /// <summary>Accounts, filtered by role, isActive, isEmailVerified or part of the email or name.</summary>
    [HttpGet("users")]
    [Authorize(Policy = PolicyNames.CanManageUsers)]
    [ProducesResponseType<ApiResponse<PagedResult<UserListItemDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Users([FromQuery] UserListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<UserListItemDto>>.Ok(await reports.GetUsersAsync(request, cancellationToken)));

    /// <summary>Enable or disable an account. This is also how a new pharmacist is approved.</summary>
    [HttpPatch("users/{userId:int}/status")]
    [Authorize(Policy = PolicyNames.CanManageUsers)]
    public async Task<IActionResult> SetUserStatus(
        int userId, UpdateUserStatusRequest request, CancellationToken cancellationToken)
    {
        await admin.SetUserStatusAsync(currentUser.UserId, userId, request.IsActive!.Value, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "User status updated"));
    }

    /// <summary>Doctors by verification status. The default is Pending.</summary>
    [HttpGet("doctors")]
    [Authorize(Policy = PolicyNames.CanManageDoctors)]
    [ProducesResponseType<ApiResponse<PagedResult<DoctorVerificationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Doctors([FromQuery] DoctorVerificationListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<DoctorVerificationDto>>.Ok(await reports.GetDoctorsByVerificationAsync(request, cancellationToken)));

    /// <summary>One doctor, to review before the decision.</summary>
    [HttpGet("doctors/{doctorId:int}")]
    [Authorize(Policy = PolicyNames.CanManageDoctors)]
    [ProducesResponseType<ApiResponse<DoctorDetailsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Doctor(int doctorId, CancellationToken cancellationToken) =>
        Ok(ApiResponse<DoctorDetailsDto>.Ok(await admin.GetDoctorAsync(doctorId, cancellationToken)));

    /// <summary>Approve or reject a doctor. The doctor gets a notification.</summary>
    [HttpPatch("doctors/{doctorId:int}/verification")]
    [Authorize(Policy = PolicyNames.CanManageDoctors)]
    public async Task<IActionResult> SetDoctorVerification(
        int doctorId, UpdateDoctorVerificationRequest request, CancellationToken cancellationToken)
    {
        await admin.SetDoctorVerificationAsync(currentUser.UserId, doctorId, request, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Doctor verification updated"));
    }

    /// <summary>Pharmacies by verification status. The default is Pending.</summary>
    [HttpGet("pharmacies")]
    [Authorize(Policy = PolicyNames.CanManagePharmacies)]
    [ProducesResponseType<ApiResponse<PagedResult<PharmacyVerificationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Pharmacies([FromQuery] VerificationRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PharmacyVerificationDto>>.Ok(await reports.GetPharmaciesByVerificationAsync(request, cancellationToken)));

    /// <summary>Approve or reject a pharmacy.</summary>
    [HttpPatch("pharmacies/{pharmacyId:int}/verification")]
    [Authorize(Policy = PolicyNames.CanManagePharmacies)]
    public async Task<IActionResult> SetPharmacyVerification(
        int pharmacyId, UpdatePharmacyVerificationRequest request, CancellationToken cancellationToken)
    {
        await admin.SetPharmacyVerificationAsync(currentUser.UserId, pharmacyId, request.Status, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Pharmacy verification updated"));
    }

    /// <summary>Who did what and when, newest first. Filters: userId, from, to.</summary>
    [HttpGet("activity-logs")]
    [Authorize(Policy = PolicyNames.CanMonitorActivity)]
    [ProducesResponseType<ApiResponse<PagedResult<ActivityDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Activity([FromQuery] ActivityLogRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<ActivityDto>>.Ok(await reports.GetActivityAsync(request, cancellationToken)));
}
