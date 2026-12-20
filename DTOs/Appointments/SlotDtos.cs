namespace EyeCare.Api.DTOs.Appointments;

/// <summary>Dates and times are Egypt local time.</summary>
public sealed record SlotDto(int SlotId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, bool IsBooked);

/// <summary>Splits a working period into equal slots, e.g. 17:00-19:00 every 30 minutes gives 4 slots.</summary>
public sealed record CreateSlotsRequest(DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, int SlotMinutes = 30);

/// <summary>Optional date range. The default is the next 30 days.</summary>
public sealed class SlotRangeRequest
{
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }
}
