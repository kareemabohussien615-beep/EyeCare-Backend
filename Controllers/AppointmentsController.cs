using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Appointments;
using EyeCare.Api.Services.Appointments;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

[ApiController]
[Authorize(Policy = PolicyNames.PatientOrVerifiedDoctor)]
[Route("api/v1/appointments")]
public class AppointmentsController(IAppointmentService appointmentService, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Book a free slot (patients only).</summary>
    [HttpPost]
    [Authorize(Policy = PolicyNames.PatientOnly)]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Book(BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var result = await appointmentService.BookAsync(currentUser.ProfileId, request, cancellationToken);
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<AppointmentDto>.Ok(result, "Appointment booked"));
    }

    /// <summary>The signed-in patient's or doctor's appointments, newest first.</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<PagedResult<AppointmentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOwn([FromQuery] AppointmentListRequest request, CancellationToken cancellationToken)
    {
        var result = await appointmentService.GetOwnAsync(currentUser.Role, currentUser.ProfileId, request, cancellationToken);
        return Ok(ApiResponse<PagedResult<AppointmentDto>>.Ok(result));
    }

    /// <summary>One of the signed-in user's appointments.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await appointmentService.GetOwnByIdAsync(currentUser.Role, currentUser.ProfileId, id, cancellationToken);
        return Ok(ApiResponse<AppointmentDto>.Ok(result));
    }

    /// <summary>Cancel a future appointment. The slot becomes free again.</summary>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await appointmentService.CancelAsync(currentUser.Role, currentUser.ProfileId, id, cancellationToken);
        return Ok(ApiResponse<AppointmentDto>.Ok(result, "Appointment cancelled"));
    }

    /// <summary>Mark a visit as Completed or NoShow (doctors only).</summary>
    [HttpPut("{id:int}/status")]
    [Authorize(Policy = PolicyNames.VerifiedDoctor)]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateAppointmentStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await appointmentService.UpdateStatusAsync(currentUser.ProfileId, id, request.Status, cancellationToken);
        return Ok(ApiResponse<AppointmentDto>.Ok(result, "Status updated"));
    }
}
