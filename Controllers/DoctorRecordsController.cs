using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Records;
using EyeCare.Api.Services.Records;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

/// <summary>The signed-in doctor's own cases and prescriptions.</summary>
[ApiController]
[Authorize(Policy = PolicyNames.VerifiedDoctor)]
[Route("api/v1/doctors/me")]
public class DoctorRecordsController(IRecordService records, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>AI results assigned to me, e.g. ?status=Pending for the ones waiting for me.</summary>
    [HttpGet("cases")]
    [ProducesResponseType<ApiResponse<PagedResult<DoctorCaseDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cases([FromQuery] CaseListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<DoctorCaseDto>>.Ok(
            await records.GetDoctorCasesAsync(currentUser.ProfileId, request, cancellationToken)));

    /// <summary>Prescriptions I wrote.</summary>
    [HttpGet("prescriptions")]
    [ProducesResponseType<ApiResponse<PagedResult<PrescriptionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Prescriptions([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PrescriptionDto>>.Ok(
            await records.GetDoctorPrescriptionsAsync(currentUser.ProfileId, request, cancellationToken)));
}
