using EyeCare.Api.Common.Constants;

namespace EyeCare.Api.Models;

/// <summary>
/// Doctor-specific profile linked one-to-one to a <see cref="User"/> account.
/// The existing database already has ten doctors, so DoctorId is kept as the
/// identity primary key.
/// </summary>
public class Doctor : BaseEntity
{
    public int DoctorId { get; set; }

    /// <summary>Unique foreign key to the owning user account.</summary>
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string LicenseNo { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public string? Bio { get; set; }

    public string VerificationStatus { get; set; } = VerificationStatuses.Pending;

    public int SpecializationId { get; set; }

    public User User { get; set; } = null!;

    public Specialization Specialization { get; set; } = null!;

    public ICollection<DoctorAvailability> Availabilities { get; set; } = new List<DoctorAvailability>();

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public ICollection<DoctorReview> Reviews { get; set; } = new List<DoctorReview>();

    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
