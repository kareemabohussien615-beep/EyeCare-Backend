namespace EyeCare.Api.Models;

/// <summary>
/// A booking between a patient and a doctor for one availability slot.
/// </summary>
public class Appointment : BaseEntity
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    /// <summary>Only one appointment that is not cancelled can occupy a slot.</summary>
    public int SlotId { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public Patient Patient { get; set; } = null!;

    public Doctor Doctor { get; set; } = null!;

    public DoctorAvailability Slot { get; set; } = null!;

    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    /// <summary>Set when this appointment was created as a review follow-up.</summary>
    public DoctorReview? FollowUpReview { get; set; }
}
