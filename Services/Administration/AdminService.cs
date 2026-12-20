using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.DTOs.Admin;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Activity;
using EyeCare.Api.Services.Auth;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Administration;

public sealed class AdminService(IUnitOfWork uow, IActivityLogService activityLog) : IAdminService
{
    public async Task<DoctorDetailsDto> GetDoctorAsync(int doctorId, CancellationToken cancellationToken = default) =>
        await uow.Doctors.Query().AsNoTracking()
            .Where(d => d.DoctorId == doctorId)
            .Select(d => new DoctorDetailsDto(
                d.DoctorId, d.UserId, d.FullName, d.User.Email, d.User.Phone, d.LicenseNo, d.City,
                d.Specialization.Name, d.VerificationStatus,
                DateTime.SpecifyKind(d.User.CreatedAt, DateTimeKind.Utc), d.ConsultationFee, d.Bio))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException("The doctor was not found.");

    public async Task SetDoctorVerificationAsync(
        int adminUserId, int doctorId, UpdateDoctorVerificationRequest request,
        CancellationToken cancellationToken = default)
    {
        var doctor = await uow.Doctors.GetByIdAsync(doctorId)
            ?? throw new NotFoundException("The doctor was not found.");

        // Repeating the same decision must not notify the doctor again.
        if (doctor.VerificationStatus == request.Status)
        {
            return;
        }

        doctor.VerificationStatus = request.Status;

        // Saved together, so a decision never goes without its notification.
        var (title, message) = DescribeDecision(request);
        await uow.Notifications.AddAsync(
            new Notification { UserId = doctor.UserId, Title = title, Message = message }, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        await activityLog.LogAsync(adminUserId, request.Status switch
        {
            VerificationStatuses.Verified => ActivityActions.DoctorVerified,
            VerificationStatuses.Rejected => ActivityActions.DoctorRejected,
            _ => ActivityActions.DoctorSetPending
        });
    }

    public async Task SetUserStatusAsync(
        int adminUserId, int userId, bool isActive, CancellationToken cancellationToken = default)
    {
        if (userId == adminUserId && !isActive)
        {
            throw new BadRequestException("You cannot deactivate your own account.");
        }

        var user = await uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("The user was not found.");

        if (user.IsActive == isActive)
        {
            return;
        }

        user.IsActive = isActive;

        await uow.ExecuteInTransactionAsync(async () =>
        {
            await uow.SaveChangesAsync(cancellationToken);

            if (!isActive)
            {
                await uow.RefreshTokens.RevokeAllAsync(userId, cancellationToken);
            }
        });

        await activityLog.LogAsync(adminUserId, ActivityActions.UserStatusChanged);
    }

    public async Task SetPharmacyVerificationAsync(
        int adminUserId, int pharmacyId, string status, CancellationToken cancellationToken = default)
    {
        var pharmacy = await uow.Pharmacies.GetByIdAsync(pharmacyId)
            ?? throw new NotFoundException("The pharmacy was not found.");

        if (pharmacy.VerificationStatus == status)
        {
            return;
        }

        pharmacy.VerificationStatus = status;
        await uow.SaveChangesAsync(cancellationToken);

        await activityLog.LogAsync(adminUserId, status switch
        {
            VerificationStatuses.Verified => ActivityActions.PharmacyVerified,
            VerificationStatuses.Rejected => ActivityActions.PharmacyRejected,
            _ => ActivityActions.PharmacySetPending
        });
    }

    private static (string Title, string Message) DescribeDecision(UpdateDoctorVerificationRequest request) =>
        request.Status switch
        {
            VerificationStatuses.Verified =>
                ("Account Approved", "Your account was approved. You can now use all the doctor features."),
            VerificationStatuses.Rejected =>
                ("Account Rejected", string.IsNullOrWhiteSpace(request.Reason)
                    ? "Your account was not approved."
                    : $"Your account was not approved. Reason: {request.Reason.Trim()}"),
            _ => ("Account Under Review", "Your account is being reviewed again by an admin.")
        };
}
