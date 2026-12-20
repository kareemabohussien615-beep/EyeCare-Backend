namespace EyeCare.Api.DTOs.Appointments;

public sealed record BookAppointmentRequest(int SlotId, string Type, string? Notes = null);

/// <summary>Set by the doctor after the visit: Completed or NoShow.</summary>
public sealed record UpdateAppointmentStatusRequest(string Status);

/// <summary>Date and times are Egypt local time.</summary>
public sealed record AppointmentDto(
    int AppointmentId,
    int SlotId,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string Type,
    string Status,
    string? Notes,
    int DoctorId,
    string DoctorName,
    string SpecializationName,
    int PatientId,
    string PatientName);

/// <summary>Query string of GET /api/v1/appointments. Every filter is optional.</summary>
public sealed class AppointmentListRequest
{
    public string? Status { get; init; }

    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}
