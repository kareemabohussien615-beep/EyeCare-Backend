namespace EyeCare.Api.Models;

/// <summary>
/// Patient-specific profile linked one-to-one to a <see cref="User"/> account.
/// </summary>
public class Patient : BaseEntity
{
    public int PatientId { get; set; }

    /// <summary>Unique foreign key to the owning user account.</summary>
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string Address { get; set; } = string.Empty;

    public string? MedicalNotes { get; set; }

    public User User { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public ICollection<EyeImage> EyeImages { get; set; } = new List<EyeImage>();

    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
