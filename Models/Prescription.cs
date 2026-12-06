namespace EyeCare.Api.Models;

/// <summary>
/// A prescription issued by a doctor to a patient.
/// Prescription items are outside the requested ten-entity scope.
/// </summary>
public class Prescription : BaseEntity
{
    public int PrescriptionId { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public int? AppointmentId { get; set; }

    public DateOnly IssueDate { get; set; }

    public string? Instructions { get; set; }

    public Patient Patient { get; set; } = null!;

    public Doctor Doctor { get; set; } = null!;

    public Appointment? Appointment { get; set; }
}
