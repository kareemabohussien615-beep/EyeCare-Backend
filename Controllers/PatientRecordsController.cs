using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Pharmacies;
using EyeCare.Api.DTOs.Records;
using EyeCare.Api.Services.Pharmacies;
using EyeCare.Api.Services.Records;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

/// <summary>The signed-in patient's own records.</summary>
[ApiController]
[Authorize(Policy = PolicyNames.PatientOnly)]
[Route("api/v1/patients/me")]
public class PatientRecordsController(IRecordService records, IPharmacyService pharmacies, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>My symptom checks and the advice given.</summary>
    [HttpGet("symptom-checks")]
    [ProducesResponseType<ApiResponse<PagedResult<SymptomCheckDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SymptomChecks([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<SymptomCheckDto>>.Ok(
            await records.GetSymptomChecksAsync(currentUser.ProfileId, request, cancellationToken)));

    /// <summary>My eye images with the AI result and the doctor's review.</summary>
    [HttpGet("results")]
    [ProducesResponseType<ApiResponse<PagedResult<EyeResultDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Results([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<EyeResultDto>>.Ok(
            await records.GetResultsAsync(currentUser.ProfileId, request, cancellationToken)));

    /// <summary>My prescriptions with their medicines.</summary>
    [HttpGet("prescriptions")]
    [ProducesResponseType<ApiResponse<PagedResult<PrescriptionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Prescriptions([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PrescriptionDto>>.Ok(
            await records.GetPatientPrescriptionsAsync(currentUser.ProfileId, request, cancellationToken)));

    /// <summary>Where I can buy each medicine of my prescription, cheapest first.</summary>
    [HttpGet("prescriptions/{id:int}/pharmacies")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrescriptionOffersDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> PrescriptionPharmacies(int id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyList<PrescriptionOffersDto>>.Ok(
            await pharmacies.GetPrescriptionOffersAsync(currentUser.ProfileId, id, cancellationToken)));

    /// <summary>My medicine orders with their items.</summary>
    [HttpGet("orders")]
    [ProducesResponseType<ApiResponse<PagedResult<OrderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Orders([FromQuery] OrderListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<OrderDto>>.Ok(
            await pharmacies.GetPatientOrdersAsync(currentUser.ProfileId, request, cancellationToken)));
}
