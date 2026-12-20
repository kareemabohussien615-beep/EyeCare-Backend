namespace EyeCare.Api.Common.Time;

/// <summary>
/// Slot dates and times are stored as Egypt local time, so "now" must be compared
/// in the same time zone wherever the server runs.
/// </summary>
public static class ClinicClock
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);
}
