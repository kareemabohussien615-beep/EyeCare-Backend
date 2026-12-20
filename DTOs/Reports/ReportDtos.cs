using System.ComponentModel.DataAnnotations;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Common.Time;

namespace EyeCare.Api.DTOs.Reports;

/// <summary>Query string of GET /api/v1/reports/patients-by-disease.</summary>
public sealed class PatientsByDiseaseRequest : PageRequest
{
    /// <summary>English name, as returned by GET /api/v1/reports/diseases, e.g. Cataract.</summary>
    [Required(ErrorMessage = "Disease is required")]
    [MaxLength(150)]
    public string Disease { get; init; } = string.Empty;

    /// <summary>Only results a doctor confirmed.</summary>
    public bool ConfirmedOnly { get; init; }

    [AllowedValues(null, "Male", "Female", "Other", ErrorMessage = "Gender must be Male, Female or Other")]
    public string? Gender { get; init; }

    [Range(0, 150)]
    public int? MinAge { get; init; }

    [Range(0, 150)]
    public int? MaxAge { get; init; }

    /// <summary>Only patients who have no upcoming appointment.</summary>
    public bool WithoutAppointment { get; init; }
}

/// <summary>One row per patient: the newest result that shows the disease. ReviewStatus is NotReviewed until a doctor looks at it.</summary>
public sealed record PatientWithDiseaseDto(
    int PatientId,
    string FullName,
    string Gender,
    DateOnly BirthDate,
    string Phone,
    string Disease,
    decimal ConfidenceScore,
    bool IsUncertain,
    string EyeSide,
    DateTime AnalyzedAt,
    string ReviewStatus,
    string? DoctorName)
{
    public int Age => AgeOn(BirthDate, DateOnly.FromDateTime(ClinicClock.Now));

    private static int AgeOn(DateOnly birthDate, DateOnly today) =>
        today.Year - birthDate.Year - (birthDate.AddYears(today.Year - birthDate.Year) > today ? 1 : 0);
}

public sealed record DiseaseCountDto(string Disease, int Patients, int ConfirmedPatients, decimal AverageConfidence)
{
    public string? DiseaseAr => EyeDiseases.ArabicName(Disease);
}

public sealed record DashboardDto(
    int Patients,
    int VerifiedDoctors,
    int PendingDoctors,
    int Pharmacies,
    int UpcomingAppointments,
    int AiResults,
    int PendingReviews,
    int PendingOrders,
    IReadOnlyList<NameCountDto> AppointmentsByStatus,
    IReadOnlyList<NameCountDto> UsersByRole);

public sealed record NameCountDto(string Name, int Count);

/// <summary>Ready-made numbers for dashboard charts.</summary>
public sealed record StatisticsDto(
    IReadOnlyList<NameCountDto> CommonSymptoms,
    IReadOnlyList<DiseaseGroupDto> DiseasesByAgeAndGender,
    IReadOnlyList<AiAgreementDto> AiAgreement,
    IReadOnlyList<NameCountDto> ImagesByQuality,
    IReadOnlyList<NameCountDto> AppointmentsByHour,
    IReadOnlyList<NameCountDto> DoctorsByCity,
    IReadOnlyList<NameCountDto> MostPrescribedMedicines,
    IReadOnlyList<NameCountDto> OrdersByStatus,
    IReadOnlyList<MonthlySalesDto> SalesByMonth,
    IReadOnlyList<NameCountDto> NewUsersByMonth);

public sealed record DiseaseGroupDto(string Disease, string AgeGroup, string Gender, int Patients)
{
    public string? DiseaseAr => EyeDiseases.ArabicName(Disease);
}

/// <summary>How often doctors confirmed or rejected what the AI said.</summary>
public sealed record AiAgreementDto(string Disease, int Confirmed, int Rejected);

/// <summary>Month is yyyy-MM. Cancelled orders are not counted.</summary>
public sealed record MonthlySalesDto(string Month, int Orders, decimal Revenue);

public sealed class SearchRequest : PageRequest
{
    /// <summary>Part of the name.</summary>
    [MaxLength(150)]
    public string? Search { get; init; }
}

public sealed record PatientSummaryDto(
    int PatientId, string FullName, int Images, int Appointments, int Prescriptions, int Orders, int SymptomChecks);

public sealed record DoctorRankDto(
    int DoctorId, string FullName, string SpecializationName,
    int Appointments, int Completed, int Cancelled, int NoShow, int Reviews);

public sealed record SpecializationStatsDto(string Name, int Doctors, decimal? AverageFee);

public sealed record PharmacySalesDto(int PharmacyId, string Name, int Orders, decimal DeliveredRevenue, decimal AllRevenue);

public sealed record TopMedicineDto(int MedicineId, string Name, int SoldQuantity);

public sealed class AiResultsRequest : PageRequest
{
    /// <summary>Only results marked uncertain.</summary>
    public bool UncertainOnly { get; init; }
}

public sealed record UnreviewedResultDto(
    int ImageId, int ResultNo, int PatientId, string PatientName, string Disease,
    decimal ConfidenceScore, bool IsUncertain, DateTime AnalyzedAt);

public sealed class UserListRequest : PageRequest
{
    [AllowedValues(null, Roles.Patient, Roles.Doctor, Roles.Pharmacist, Roles.Admin,
        ErrorMessage = "Role must be Patient, Doctor, Pharmacist or Admin")]
    public string? Role { get; init; }

    public bool? IsActive { get; init; }

    public bool? IsEmailVerified { get; init; }

    /// <summary>Part of the email or the full name.</summary>
    [MaxLength(200)]
    public string? Search { get; init; }
}

public sealed record UserListItemDto(
    int UserId, string Email, string Role, string? FullName, string Phone,
    bool IsActive, bool IsEmailVerified, DateTime CreatedAt);

public class VerificationRequest : PageRequest
{
    [AllowedValues(null, VerificationStatuses.Pending, VerificationStatuses.Verified, VerificationStatuses.Rejected,
        ErrorMessage = "Status must be Pending, Verified or Rejected")]
    public string? Status { get; init; } = VerificationStatuses.Pending;
}

public sealed class DoctorVerificationListRequest : VerificationRequest
{
    /// <summary>Part of the name, email or license number.</summary>
    [MaxLength(200)]
    public string? Search { get; init; }
}

public sealed record DoctorVerificationDto(
    int DoctorId, int UserId, string FullName, string Email, string Phone, string LicenseNo, string City,
    string Specialization, string VerificationStatus, DateTime CreatedAt);

public sealed record PharmacyVerificationDto(
    int PharmacyId, string Name, string Location, string Phone, int Pharmacists, string VerificationStatus);

public sealed class ActivityLogRequest : PageRequest, IValidatableObject
{
    public int? UserId { get; init; }

    /// <summary>First day (UTC).</summary>
    public DateOnly? From { get; init; }

    /// <summary>Last day, included (UTC).</summary>
    public DateOnly? To { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From > To)
        {
            yield return new ValidationResult("From must not be after To", [nameof(From)]);
        }
    }
}

public sealed record ActivityDto(int LogId, int UserId, string Email, string Role, string Action, DateTime CreatedAt);
