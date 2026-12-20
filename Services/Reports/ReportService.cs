using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Common.Time;
using EyeCare.Api.DTOs.Admin;
using EyeCare.Api.DTOs.Reports;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Reports;

public sealed class ReportService(IUnitOfWork uow) : IReportService
{
    private const string Confirmed = "Confirmed";
    private const string Rejected = "Rejected";
    private const string Pending = "Pending";

    public async Task<PagedResult<PatientWithDiseaseDto>> GetPatientsByDiseaseAsync(
        PatientsByDiseaseRequest request, int? doctorId, CancellationToken cancellationToken = default)
    {
        var disease = request.Disease.Trim();
        var results = CurrentResults(doctorId).Where(r => r.PredictedDisease == disease);

        if (request.ConfirmedOnly)
        {
            results = results.Where(r => r.DoctorReview != null && r.DoctorReview.ReviewStatus == Confirmed);
        }

        if (request.Gender is not null)
        {
            results = results.Where(r => r.EyeImage.Patient.Gender == request.Gender);
        }

        var today = DateOnly.FromDateTime(ClinicClock.Now);

        if (request.MinAge is int minAge)
        {
            var bornOnOrBefore = today.AddYears(-minAge);
            results = results.Where(r => r.EyeImage.Patient.BirthDate <= bornOnOrBefore);
        }

        if (request.MaxAge is int maxAge)
        {
            var bornAfter = today.AddYears(-maxAge - 1);
            results = results.Where(r => r.EyeImage.Patient.BirthDate > bornAfter);
        }

        if (request.WithoutAppointment)
        {
            results = results.Where(r => !r.EyeImage.Patient.Appointments.Any(
                a => a.Status == AppointmentStatuses.Scheduled && a.Slot.SlotDate >= today));
        }

        // One row per patient: drop a result when the same patient has a newer matching one.
        var matching = results;
        var newest = results.Where(r => !matching.Any(other =>
            other.EyeImage.PatientId == r.EyeImage.PatientId
            && (other.AnalyzedAt > r.AnalyzedAt
                || (other.AnalyzedAt == r.AnalyzedAt && other.ImageId > r.ImageId)
                || (other.AnalyzedAt == r.AnalyzedAt && other.ImageId == r.ImageId && other.ResultNo > r.ResultNo))));

        return await newest
            .OrderBy(r => r.EyeImage.Patient.FullName)
            .ThenBy(r => r.EyeImage.PatientId)
            .Select(r => new PatientWithDiseaseDto(
                r.EyeImage.PatientId,
                r.EyeImage.Patient.FullName,
                r.EyeImage.Patient.Gender,
                r.EyeImage.Patient.BirthDate,
                r.EyeImage.Patient.User.Phone,
                r.PredictedDisease,
                r.ConfidenceScore,
                r.IsUncertain,
                r.EyeImage.EyeSide,
                r.AnalyzedAt,
                r.DoctorReview == null ? "NotReviewed" : r.DoctorReview.ReviewStatus,
                r.DoctorReview == null ? null : r.DoctorReview.Doctor.FullName))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public async Task<IReadOnlyList<DiseaseCountDto>> GetDiseasesAsync(
        int? doctorId, CancellationToken cancellationToken = default)
    {
        return await CurrentResults(doctorId)
            .GroupBy(r => r.PredictedDisease)
            .Select(g => new
            {
                Disease = g.Key,
                Patients = g.Select(r => r.EyeImage.PatientId).Distinct().Count(),
                Confirmed = g.Where(r => r.DoctorReview != null && r.DoctorReview.ReviewStatus == Confirmed)
                    .Select(r => r.EyeImage.PatientId).Distinct().Count(),
                Average = g.Average(r => r.ConfidenceScore)
            })
            .OrderByDescending(x => x.Patients)
            .ThenBy(x => x.Disease)
            .Select(x => new DiseaseCountDto(x.Disease, x.Patients, x.Confirmed, Math.Round(x.Average, 4)))
            .ToListAsync(cancellationToken);
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(ClinicClock.Now);

        return new DashboardDto(
            await uow.Patients.Query().CountAsync(cancellationToken),
            await uow.Doctors.CountAsync(d => d.VerificationStatus == VerificationStatuses.Verified, cancellationToken),
            await uow.Doctors.CountAsync(d => d.VerificationStatus == VerificationStatuses.Pending, cancellationToken),
            await uow.Pharmacies.Query().CountAsync(cancellationToken),
            await uow.Appointments.CountAsync(
                a => a.Status == AppointmentStatuses.Scheduled && a.Slot.SlotDate >= today, cancellationToken),
            await uow.AIResults.Query().CountAsync(cancellationToken),
            await uow.DoctorReviews.CountAsync(r => r.ReviewStatus == Pending, cancellationToken),
            await uow.MedicineOrders.CountAsync(o => o.Status == Pending, cancellationToken),
            await uow.Appointments.Query().GroupBy(a => a.Status)
                .OrderBy(g => g.Key)
                .Select(g => new NameCountDto(g.Key, g.Count()))
                .ToListAsync(cancellationToken),
            await uow.Users.Query().GroupBy(u => u.Role)
                .OrderBy(g => g.Key)
                .Select(g => new NameCountDto(g.Key, g.Count()))
                .ToListAsync(cancellationToken));
    }

    public async Task<AdminStatsDto> GetAdminStatsAsync(CancellationToken cancellationToken = default)
    {
        var patients = await uow.Patients.Query().CountAsync(cancellationToken);
        var doctors = await uow.Doctors.Query()
            .GroupBy(d => d.VerificationStatus)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var total = doctors.Values.Sum();

        return new AdminStatsDto(patients + total, patients, new DoctorStatsDto(
            total,
            doctors.GetValueOrDefault(VerificationStatuses.Pending),
            doctors.GetValueOrDefault(VerificationStatuses.Verified),
            doctors.GetValueOrDefault(VerificationStatuses.Rejected)));
    }

    public async Task<StatisticsDto> GetStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var checks = uow.SymptomChecks.Query();
        NameCountDto[] symptoms =
        [
            new("Redness", await checks.CountAsync(c => c.Redness, cancellationToken)),
            new("Itching", await checks.CountAsync(c => c.Itching, cancellationToken)),
            new("Discharge", await checks.CountAsync(c => c.Discharge, cancellationToken)),
            new("Pain", await checks.CountAsync(c => c.Pain, cancellationToken))
        ];

        var today = DateOnly.FromDateTime(ClinicClock.Now);
        DateOnly turned18 = today.AddYears(-18), turned40 = today.AddYears(-40), turned60 = today.AddYears(-60);
        var diseases = await CurrentResults(null)
            .Select(r => new
            {
                r.PredictedDisease,
                r.EyeImage.PatientId,
                r.EyeImage.Patient.Gender,
                AgeGroup = r.EyeImage.Patient.BirthDate > turned18 ? "0-17"
                    : r.EyeImage.Patient.BirthDate > turned40 ? "18-39"
                    : r.EyeImage.Patient.BirthDate > turned60 ? "40-59"
                    : "60+"
            })
            .GroupBy(x => new { x.PredictedDisease, x.AgeGroup, x.Gender })
            .Select(g => new { g.Key, Patients = g.Select(x => x.PatientId).Distinct().Count() })
            .ToListAsync(cancellationToken);

        var agreement = await uow.DoctorReviews.Query()
            .Where(r => r.ReviewStatus == Confirmed || r.ReviewStatus == Rejected)
            .GroupBy(r => r.AIResult.PredictedDisease)
            .OrderBy(g => g.Key)
            .Select(g => new AiAgreementDto(
                g.Key, g.Count(r => r.ReviewStatus == Confirmed), g.Count(r => r.ReviewStatus == Rejected)))
            .ToListAsync(cancellationToken);

        var hours = await uow.Appointments.Query()
            .Where(a => a.Status != AppointmentStatuses.Cancelled)
            .GroupBy(a => a.Slot.StartTime.Hour)
            .Select(g => new { Hour = g.Key, Count = g.Count() })
            .OrderBy(x => x.Hour)
            .ToListAsync(cancellationToken);

        var sales = await uow.MedicineOrders.Query()
            .Where(o => o.Status != "Cancelled")
            .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Orders = g.Count(), Revenue = g.Sum(o => o.TotalPrice) })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync(cancellationToken);

        var newUsers = await uow.Users.Query()
            .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync(cancellationToken);

        return new StatisticsDto(
            symptoms.OrderByDescending(s => s.Count).ToList(),
            diseases
                .OrderBy(x => x.Key.PredictedDisease).ThenBy(x => x.Key.AgeGroup).ThenBy(x => x.Key.Gender)
                .Select(x => new DiseaseGroupDto(x.Key.PredictedDisease, x.Key.AgeGroup, x.Key.Gender, x.Patients))
                .ToList(),
            agreement,
            await CountByAsync(uow.EyeImages.Query().GroupBy(i => i.QualityStatus), cancellationToken),
            hours.Select(h => new NameCountDto($"{h.Hour:00}:00", h.Count)).ToList(),
            await CountByAsync(uow.Doctors.Query().GroupBy(d => d.City), cancellationToken),
            await CountByAsync(uow.PrescriptionItems.Query().GroupBy(i => i.MedicineName), cancellationToken),
            await CountByAsync(uow.MedicineOrders.Query().GroupBy(o => o.Status), cancellationToken),
            sales.Select(s => new MonthlySalesDto($"{s.Year}-{s.Month:00}", s.Orders, s.Revenue)).ToList(),
            newUsers.Select(u => new NameCountDto($"{u.Year}-{u.Month:00}", u.Count)).ToList());
    }

    public Task<PagedResult<PatientSummaryDto>> GetPatientSummariesAsync(
        SearchRequest request, CancellationToken cancellationToken = default)
    {
        var orders = uow.MedicineOrders.Query();
        var checks = uow.SymptomChecks.Query();
        var query = uow.Patients.Query().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(p => p.FullName.Contains(search));
        }

        return query
            .OrderBy(p => p.FullName).ThenBy(p => p.PatientId)
            .Select(p => new PatientSummaryDto(
                p.PatientId, p.FullName, p.EyeImages.Count, p.Appointments.Count, p.Prescriptions.Count,
                orders.Count(o => o.PatientId == p.PatientId),
                checks.Count(c => c.PatientId == p.PatientId)))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<DoctorRankDto>> GetDoctorRankingAsync(
        PageRequest request, CancellationToken cancellationToken = default)
    {
        return uow.Doctors.Query().AsNoTracking()
            .OrderByDescending(d => d.Appointments.Count).ThenBy(d => d.FullName).ThenBy(d => d.DoctorId)
            .Select(d => new DoctorRankDto(
                d.DoctorId, d.FullName, d.Specialization.Name,
                d.Appointments.Count,
                d.Appointments.Count(a => a.Status == AppointmentStatuses.Completed),
                d.Appointments.Count(a => a.Status == AppointmentStatuses.Cancelled),
                d.Appointments.Count(a => a.Status == AppointmentStatuses.NoShow),
                d.Reviews.Count))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public async Task<IReadOnlyList<SpecializationStatsDto>> GetSpecializationStatsAsync(
        CancellationToken cancellationToken = default)
    {
        return await uow.Specializations.Query().AsNoTracking()
            .OrderByDescending(s => s.Doctors.Count).ThenBy(s => s.Name)
            .Select(s => new SpecializationStatsDto(
                s.Name, s.Doctors.Count, s.Doctors.Average(d => (decimal?)d.ConsultationFee)))
            .ToListAsync(cancellationToken);
    }

    public Task<PagedResult<PharmacySalesDto>> GetPharmacySalesAsync(
        PageRequest request, CancellationToken cancellationToken = default)
    {
        var orders = uow.MedicineOrders.Query();

        return uow.Pharmacies.Query().AsNoTracking()
            .Select(p => new
            {
                p.PharmacyId,
                p.Name,
                Orders = orders.Count(o => o.PharmacyId == p.PharmacyId),
                Delivered = orders.Where(o => o.PharmacyId == p.PharmacyId && o.Status == "Delivered")
                    .Sum(o => o.TotalPrice),
                All = orders.Where(o => o.PharmacyId == p.PharmacyId && o.Status != "Cancelled")
                    .Sum(o => o.TotalPrice)
            })
            .OrderByDescending(x => x.All).ThenBy(x => x.PharmacyId)
            .Select(x => new PharmacySalesDto(x.PharmacyId, x.Name, x.Orders, x.Delivered, x.All))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<TopMedicineDto>> GetTopMedicinesAsync(
        PageRequest request, CancellationToken cancellationToken = default)
    {
        return uow.OrderItems.Query()
            .Where(i => i.Order.Status != "Cancelled")
            .GroupBy(i => new { i.MedicineId, i.Medicine.Name })
            .Select(g => new { g.Key.MedicineId, g.Key.Name, Sold = g.Sum(i => i.Quantity) })
            .OrderByDescending(x => x.Sold).ThenBy(x => x.MedicineId)
            .Select(x => new TopMedicineDto(x.MedicineId, x.Name, x.Sold))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<UnreviewedResultDto>> GetUnreviewedResultsAsync(
        AiResultsRequest request, CancellationToken cancellationToken = default)
    {
        return uow.AIResults.Query().AsNoTracking()
            .Where(r => r.DoctorReview == null && (!request.UncertainOnly || r.IsUncertain))
            .OrderBy(r => r.ConfidenceScore).ThenBy(r => r.ImageId).ThenBy(r => r.ResultNo)
            .Select(r => new UnreviewedResultDto(
                r.ImageId, r.ResultNo, r.EyeImage.PatientId, r.EyeImage.Patient.FullName, r.PredictedDisease,
                r.ConfidenceScore, r.IsUncertain, r.AnalyzedAt))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<UserListItemDto>> GetUsersAsync(
        UserListRequest request, CancellationToken cancellationToken = default)
    {
        var query = uow.Users.Query().AsNoTracking();

        if (request.Role is not null)
        {
            query = query.Where(u => u.Role == request.Role);
        }

        if (request.IsActive is bool isActive)
        {
            query = query.Where(u => u.IsActive == isActive);
        }

        if (request.IsEmailVerified is bool isEmailVerified)
        {
            query = query.Where(u => u.IsEmailVerified == isEmailVerified);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(u => u.Email.Contains(search)
                || (u.Patient != null && u.Patient.FullName.Contains(search))
                || (u.Doctor != null && u.Doctor.FullName.Contains(search)));
        }

        return query
            .OrderBy(u => u.UserId)
            .Select(u => new UserListItemDto(
                u.UserId, u.Email, u.Role,
                u.Patient != null ? u.Patient.FullName : u.Doctor != null ? u.Doctor.FullName : null,
                u.Phone, u.IsActive, u.IsEmailVerified, DateTime.SpecifyKind(u.CreatedAt, DateTimeKind.Utc)))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<DoctorVerificationDto>> GetDoctorsByVerificationAsync(
        DoctorVerificationListRequest request, CancellationToken cancellationToken = default)
    {
        var query = uow.Doctors.Query().AsNoTracking()
            .Where(d => request.Status == null || d.VerificationStatus == request.Status);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(d => d.FullName.Contains(search)
                || d.User.Email.Contains(search)
                || d.LicenseNo.Contains(search));
        }

        return query
            .OrderBy(d => d.DoctorId)
            .Select(d => new DoctorVerificationDto(
                d.DoctorId, d.UserId, d.FullName, d.User.Email, d.User.Phone, d.LicenseNo, d.City,
                d.Specialization.Name, d.VerificationStatus,
                DateTime.SpecifyKind(d.User.CreatedAt, DateTimeKind.Utc)))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<PharmacyVerificationDto>> GetPharmaciesByVerificationAsync(
        VerificationRequest request, CancellationToken cancellationToken = default)
    {
        var pharmacists = uow.Pharmacists.Query();

        return uow.Pharmacies.Query().AsNoTracking()
            .Where(p => request.Status == null || p.VerificationStatus == request.Status)
            .OrderBy(p => p.PharmacyId)
            .Select(p => new PharmacyVerificationDto(
                p.PharmacyId, p.Name, p.Location, p.Phone,
                pharmacists.Count(x => x.PharmacyId == p.PharmacyId), p.VerificationStatus))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<ActivityDto>> GetActivityAsync(
        ActivityLogRequest request, CancellationToken cancellationToken = default)
    {
        var query = uow.ActivityLogs.Query().AsNoTracking();

        if (request.UserId is int userId)
        {
            query = query.Where(l => l.UserId == userId);
        }

        if (request.From is DateOnly from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue);
            query = query.Where(l => l.CreatedAt >= start);
        }

        if (request.To is DateOnly to)
        {
            var end = to.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(l => l.CreatedAt <= end);
        }

        return query
            .OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.LogId)
            .Select(l => new ActivityDto(
                l.LogId, l.UserId, l.User.Email, l.User.Role, l.Action,
                DateTime.SpecifyKind(l.CreatedAt, DateTimeKind.Utc)))
            .ToPagedResultAsync(request, cancellationToken);
    }

    /// <summary>The ten biggest groups.</summary>
    private static async Task<IReadOnlyList<NameCountDto>> CountByAsync<T>(
        IQueryable<IGrouping<string, T>> groups, CancellationToken cancellationToken) =>
        await groups
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ThenBy(x => x.Name)
            .Take(10)
            .Select(x => new NameCountDto(x.Name, x.Count))
            .ToListAsync(cancellationToken);

    /// <summary>
    /// What we currently believe about each image: every result a doctor confirmed, plus the
    /// latest AI result unless a doctor rejected it. A doctor sees only their own patients:
    /// people they review or who booked with them.
    /// </summary>
    private IQueryable<AIResult> CurrentResults(int? doctorId)
    {
        var query = uow.AIResults.Query().AsNoTracking()
            .Where(r => (r.DoctorReview != null && r.DoctorReview.ReviewStatus == Confirmed)
                || ((r.DoctorReview == null || r.DoctorReview.ReviewStatus != Rejected)
                    && !r.EyeImage.AIResults.Any(later => later.ResultNo > r.ResultNo)));

        if (doctorId is int id)
        {
            query = query.Where(r =>
                r.EyeImage.Patient.Appointments.Any(a => a.DoctorId == id)
                || r.EyeImage.Patient.EyeImages.Any(i => i.AIResults.Any(
                    x => x.DoctorReview != null && x.DoctorReview.DoctorId == id)));
        }

        return query;
    }
}
