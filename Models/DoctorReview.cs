namespace EyeCare.Api.Models;

/// <summary>
/// A doctor's review of one AI result.
/// </summary>
public class DoctorReview : BaseEntity
{
    public int ReviewId { get; set; }

    /// <summary>Part of the unique link to the reviewed <see cref="AIResult"/>.</summary>
    public int ImageId { get; set; }

    /// <summary>Part of the unique link to the reviewed <see cref="AIResult"/>.</summary>
    public int ResultNo { get; set; }

    public int DoctorId { get; set; }

    public DateTime AssignedAt { get; set; }

    public string ReviewStatus { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public string? Recommendations { get; set; }

    public DateTime? ReviewDate { get; set; }

    /// <summary>Optional follow-up appointment created from this review.</summary>
    public int? FollowUpAppointmentId { get; set; }

    public AIResult AIResult { get; set; } = null!;

    public Doctor Doctor { get; set; } = null!;

    public Appointment? FollowUpAppointment { get; set; }
}
