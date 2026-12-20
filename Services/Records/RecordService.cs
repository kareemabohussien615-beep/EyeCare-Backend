using System.Linq.Expressions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Records;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Records;

public sealed class RecordService(IUnitOfWork uow) : IRecordService
{
    private const string Pending = "Pending";

    public Task<PagedResult<SymptomCheckDto>> GetSymptomChecksAsync(
        int patientId, PageRequest request, CancellationToken cancellationToken = default)
    {
        return uow.SymptomChecks.Query().AsNoTracking()
            .Where(c => c.PatientId == patientId)
            .OrderByDescending(c => c.CheckDate).ThenByDescending(c => c.CheckId)
            .Select(c => new SymptomCheckDto(
                c.CheckId, c.CheckDate, c.AffectedEye, c.Redness, c.Itching, c.Discharge, c.Pain,
                c.Summary, c.Advice, c.RecommendDoctor))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<EyeResultDto>> GetResultsAsync(
        int patientId, PageRequest request, CancellationToken cancellationToken = default)
    {
        return uow.AIResults.Query().AsNoTracking()
            .Where(r => r.EyeImage.PatientId == patientId)
            .OrderByDescending(r => r.AnalyzedAt).ThenByDescending(r => r.ImageId).ThenByDescending(r => r.ResultNo)
            .Select(r => new EyeResultDto(
                r.ImageId, r.ResultNo, r.EyeImage.ImageType, r.EyeImage.EyeSide, r.EyeImage.QualityStatus, r.EyeImage.UploadDate,
                r.PredictedDisease, r.ConfidenceScore, r.IsUncertain, r.AnalyzedAt,
                r.DoctorReview == null ? "NotReviewed" : r.DoctorReview.ReviewStatus,
                r.DoctorReview == null ? null : r.DoctorReview.Doctor.FullName,
                r.DoctorReview == null || r.DoctorReview.ReviewStatus == Pending ? null : r.DoctorReview.Notes,
                r.DoctorReview == null || r.DoctorReview.ReviewStatus == Pending ? null : r.DoctorReview.Recommendations,
                r.DoctorReview == null || r.DoctorReview.FollowUpAppointment == null
                    ? null
                    : (DateOnly?)r.DoctorReview.FollowUpAppointment.Slot.SlotDate))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<PrescriptionDto>> GetPatientPrescriptionsAsync(
        int patientId, PageRequest request, CancellationToken cancellationToken = default) =>
        GetPrescriptionsAsync(p => p.PatientId == patientId, request, cancellationToken);

    public Task<PagedResult<PrescriptionDto>> GetDoctorPrescriptionsAsync(
        int doctorId, PageRequest request, CancellationToken cancellationToken = default) =>
        GetPrescriptionsAsync(p => p.DoctorId == doctorId, request, cancellationToken);

    public Task<PagedResult<DoctorCaseDto>> GetDoctorCasesAsync(
        int doctorId, CaseListRequest request, CancellationToken cancellationToken = default)
    {
        return uow.DoctorReviews.Query().AsNoTracking()
            .Where(r => r.DoctorId == doctorId && (request.Status == null || r.ReviewStatus == request.Status))
            .OrderByDescending(r => r.AssignedAt).ThenByDescending(r => r.ReviewId)
            .Select(r => new DoctorCaseDto(
                r.ReviewId, r.ImageId, r.ResultNo,
                r.AIResult.EyeImage.PatientId, r.AIResult.EyeImage.Patient.FullName, r.AIResult.EyeImage.EyeSide,
                r.AIResult.PredictedDisease, r.AIResult.ConfidenceScore, r.AIResult.IsUncertain, r.AssignedAt,
                r.ReviewStatus, r.Notes, r.Recommendations,
                r.FollowUpAppointment == null ? null : (DateOnly?)r.FollowUpAppointment.Slot.SlotDate))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<NotificationDto>> GetNotificationsAsync(
        int userId, NotificationListRequest request, CancellationToken cancellationToken = default)
    {
        return uow.Notifications.Query().AsNoTracking()
            .Where(n => n.UserId == userId && (!request.UnreadOnly || !n.IsRead))
            .OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.NotificationId)
            .Select(n => new NotificationDto(n.NotificationId, n.Title, n.Message, n.IsRead, n.CreatedAt))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public async Task<UnreadCountDto> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default) =>
        new(await uow.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken));

    private Task<PagedResult<PrescriptionDto>> GetPrescriptionsAsync(
        Expression<Func<Prescription, bool>> owner, PageRequest request, CancellationToken cancellationToken)
    {
        var items = uow.PrescriptionItems.Query();

        return uow.Prescriptions.Query().AsNoTracking()
            .Where(owner)
            .OrderByDescending(p => p.IssueDate).ThenByDescending(p => p.PrescriptionId)
            .Select(p => new PrescriptionDto(
                p.PrescriptionId, p.IssueDate, p.Instructions,
                p.PatientId, p.Patient.FullName, p.DoctorId, p.Doctor.FullName,
                items.Where(i => i.PrescriptionId == p.PrescriptionId)
                    .OrderBy(i => i.ItemNo)
                    .Select(i => new PrescriptionItemDto(i.ItemNo, i.MedicineName, i.Dosage, i.Frequency, i.Duration))
                    .ToList()))
            .ToPagedResultAsync(request, cancellationToken);
    }
}
