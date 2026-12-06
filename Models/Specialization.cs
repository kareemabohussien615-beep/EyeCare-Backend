namespace EyeCare.Api.Models;

/// <summary>
/// A medical specialization such as Retina or Glaucoma.
/// </summary>
public class Specialization : BaseEntity
{
    public int SpecializationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
