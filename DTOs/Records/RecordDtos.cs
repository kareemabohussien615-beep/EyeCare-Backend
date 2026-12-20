using System.ComponentModel.DataAnnotations;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;

namespace EyeCare.Api.DTOs.Records;

public sealed record SymptomCheckDto(
    int CheckId, DateTime CheckDate, string AffectedEye, bool Redness, bool Itching, bool Discharge, bool Pain,
    string Summary, string Advice, bool RecommendDoctor);

/// <summary>
/// An AI result of the patient. Notes and recommendations appear only after the doctor
/// finishes the review (ReviewStatus is neither NotReviewed nor Pending).
/// </summary>
public sealed record EyeResultDto(
    int ImageId, int ResultNo, string ImageType, string EyeSide, string QualityStatus, DateTime UploadDate,
    string Disease, decimal ConfidenceScore, bool IsUncertain, DateTime AnalyzedAt,
    string ReviewStatus, string? DoctorName, string? Notes, string? Recommendations, DateOnly? FollowUpDate)
{
    public string? DiseaseAr => EyeDiseases.ArabicName(Disease);
}

public sealed record PrescriptionDto(
    int PrescriptionId, DateOnly IssueDate, string? Instructions,
    int PatientId, string PatientName, int DoctorId, string DoctorName, IReadOnlyList<PrescriptionItemDto> Items);

public sealed record PrescriptionItemDto(int ItemNo, string MedicineName, string Dosage, string Frequency, string Duration);

public sealed class CaseListRequest : PageRequest
{
    [AllowedValues(null, "Pending", "Confirmed", "NeedsFollowUp", "Rejected",
        ErrorMessage = "Status must be Pending, Confirmed, NeedsFollowUp or Rejected")]
    public string? Status { get; init; }
}

/// <summary>A result assigned to the signed-in doctor.</summary>
public sealed record DoctorCaseDto(
    int ReviewId, int ImageId, int ResultNo, int PatientId, string PatientName, string EyeSide,
    string Disease, decimal ConfidenceScore, bool IsUncertain, DateTime AssignedAt,
    string ReviewStatus, string? Notes, string? Recommendations, DateOnly? FollowUpDate)
{
    public string? DiseaseAr => EyeDiseases.ArabicName(Disease);
}

public sealed class NotificationListRequest : PageRequest
{
    public bool UnreadOnly { get; init; }
}

public sealed record NotificationDto(int NotificationId, string Title, string Message, bool IsRead, DateTime CreatedAt);

public sealed record UnreadCountDto(int Unread);
