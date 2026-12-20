using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Extensions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Appointments;
using EyeCare.Api.Services.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

[ApiController]
[Authorize(Roles = $"{Roles.Patient},{Roles.Doctor}")]
[Route("api/v1/appointments")]
public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    private string Role => User.IsInRole(Roles.Doctor) ? Roles.Doctor : Roles.Patient;

    /// <summary>Book a free slot (patients only).</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Patient)]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Book(BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var result = await appointmentService.BookAsync(User.GetProfileId(), request, cancellationToken);
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<AppointmentDto>.Ok(result, "Appointment booked"));
    }

    /// <summary>The signed-in patient's or doctor's appointments, newest first.</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<PagedResult<AppointmentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOwn([FromQuery] AppointmentListRequest request, CancellationToken cancellationToken)
    {
        var result = await appointmentService.GetOwnAsync(Role, User.GetProfileId(), request, cancellationToken);
        return Ok(ApiResponse<PagedResult<AppointmentDto>>.Ok(result));
    }

    /// <summary>One of the signed-in user's appointments.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await appointmentService.GetOwnByIdAsync(Role, User.GetProfileId(), id, cancellationToken);
        return Ok(ApiResponse<AppointmentDto>.Ok(result));
    }

    /// <summary>Cancel a future appointment. The slot becomes free again.</summary>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await appointmentService.CancelAsync(Role, User.GetProfileId(), id, cancellationToken);
        return Ok(ApiResponse<AppointmentDto>.Ok(result, "Appointment cancelled"));
    }

    /// <summary>Mark a visit as Completed or NoShow (doctors only).</summary>
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = Roles.Doctor)]
    [ProducesResponseType<ApiResponse<AppointmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateAppointmentStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await appointmentService.UpdateStatusAsync(User.GetProfileId(), id, request.Status, cancellationToken);
        return Ok(ApiResponse<AppointmentDto>.Ok(result, "Status updated"));
    }
}
