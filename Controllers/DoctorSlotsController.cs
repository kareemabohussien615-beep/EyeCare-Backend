using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Appointments;
using EyeCare.Api.Services.Appointments;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

[ApiController]
[Route("api/v1/doctors")]
public class DoctorSlotsController(ISlotService slotService, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Free slots a patient can book. The default range is the next 30 days.</summary>
    [HttpGet("{doctorId:int}/slots")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlotDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFreeSlots(
        int doctorId, [FromQuery] SlotRangeRequest range, CancellationToken cancellationToken)
    {
        var result = await slotService.GetFreeSlotsAsync(doctorId, range, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<SlotDto>>.Ok(result));
    }

    /// <summary>The signed-in doctor's schedule, booked and free.</summary>
    [HttpGet("me/slots")]
    [Authorize(Policy = PolicyNames.VerifiedDoctor)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlotDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOwnSlots([FromQuery] SlotRangeRequest range, CancellationToken cancellationToken)
    {
        var result = await slotService.GetOwnSlotsAsync(currentUser.ProfileId, range, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<SlotDto>>.Ok(result));
    }

    /// <summary>Add a working period, split into slots.</summary>
    [HttpPost("me/slots")]
    [Authorize(Policy = PolicyNames.VerifiedDoctor)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlotDto>>>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSlots(CreateSlotsRequest request, CancellationToken cancellationToken)
    {
        var result = await slotService.CreateSlotsAsync(currentUser.ProfileId, request, cancellationToken);
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<IReadOnlyList<SlotDto>>.Ok(result, "Slots created"));
    }

    /// <summary>Delete a slot that was never booked.</summary>
    [HttpDelete("me/slots/{slotId:int}")]
    [Authorize(Policy = PolicyNames.VerifiedDoctor)]
    public async Task<IActionResult> DeleteSlot(int slotId, CancellationToken cancellationToken)
    {
        await slotService.DeleteSlotAsync(currentUser.ProfileId, slotId, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Slot deleted"));
    }
}
