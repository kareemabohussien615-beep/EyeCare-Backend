namespace EyeCare.Api.Models;

/// <summary>
/// A single bookable time slot offered by a doctor.
/// </summary>
public class DoctorAvailability : BaseEntity
{
    public int SlotId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly SlotDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool IsBooked { get; set; }

    public Doctor Doctor { get; set; } = null!;

    /// <summary>At most one is not cancelled; cancelled bookings are kept as history.</summary>
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
