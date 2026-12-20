using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Reports;
using EyeCare.Api.Services.Reports;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

/// <summary>Admins see every patient; doctors see only their own patients.</summary>
[ApiController]
[Authorize(Policy = PolicyNames.AdminOrVerifiedDoctor)]
[Route("api/v1/reports")]
public class DiseaseReportsController(IReportService reports, ICurrentUserService currentUser) : ControllerBase
{
    private int? OwnDoctorId => currentUser.Role == Roles.Doctor ? currentUser.ProfileId : null;

    /// <summary>Who has a disease, e.g. ?disease=Cataract. Optional: confirmedOnly, gender, minAge, maxAge, withoutAppointment.</summary>
    [HttpGet("patients-by-disease")]
    [ProducesResponseType<ApiResponse<PagedResult<PatientWithDiseaseDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> PatientsByDisease(
        [FromQuery] PatientsByDiseaseRequest request, CancellationToken cancellationToken)
    {
        var result = await reports.GetPatientsByDiseaseAsync(request, OwnDoctorId, cancellationToken);
        return Ok(ApiResponse<PagedResult<PatientWithDiseaseDto>>.Ok(result));
    }

    /// <summary>Number of patients per disease, for charts and the disease filter.</summary>
    [HttpGet("diseases")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DiseaseCountDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Diseases(CancellationToken cancellationToken)
    {
        var result = await reports.GetDiseasesAsync(OwnDoctorId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DiseaseCountDto>>.Ok(result));
    }
}
