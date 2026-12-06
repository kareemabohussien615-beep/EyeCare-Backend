namespace EyeCare.Api.Models;

/// <summary>
/// A system account. A user can be a patient, a doctor, or (in future) an admin.
/// </summary>
public class User : BaseEntity
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Optional 1:1 profile navigations. A user is normally either a patient or a doctor.
    public Patient? Patient { get; set; }

    public Doctor? Doctor { get; set; }
}
