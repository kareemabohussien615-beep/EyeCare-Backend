namespace EyeCare.Api.Common.Constants;

/// <summary>Values allowed by CK_Appointments_Status.</summary>
public static class AppointmentStatuses
{
    public const string Scheduled = "Scheduled";

    public const string Completed = "Completed";

    public const string Cancelled = "Cancelled";

    public const string NoShow = "NoShow";

    public static readonly string[] All = [Scheduled, Completed, Cancelled, NoShow];
}

/// <summary>Values allowed by CK_Appointments_Type.</summary>
public static class AppointmentTypes
{
    public static readonly string[] All = ["InPerson", "Video", "FollowUp"];
}
