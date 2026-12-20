namespace EyeCare.Api.DTOs.Doctors;

/// <summary>
/// Query string of GET /api/v1/doctors. Every filter is optional.
/// </summary>
public sealed class DoctorSearchRequest
{
    /// <summary>Part of the doctor's name.</summary>
    public string? Name { get; init; }

    public string? City { get; init; }

    public int? SpecializationId { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}
