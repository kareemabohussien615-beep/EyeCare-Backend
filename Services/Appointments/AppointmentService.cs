using System.Linq.Expressions;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Common.Time;
using EyeCare.Api.DTOs.Appointments;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Appointments;

public sealed class AppointmentService(IUnitOfWork uow) : IAppointmentService
{
    private static readonly Expression<Func<Appointment, AppointmentDto>> ToDto = a => new AppointmentDto(
        a.AppointmentId,
        a.SlotId,
        a.Slot.SlotDate,
        a.Slot.StartTime,
        a.Slot.EndTime,
        a.Type,
        a.Status,
        a.Notes,
        a.DoctorId,
        a.Doctor.FullName,
        a.Doctor.Specialization.Name,
        a.PatientId,
        a.Patient.FullName);

    public async Task<AppointmentDto> BookAsync(
        int patientId, BookAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var slot = await uow.DoctorAvailabilities.Query()
            .FirstOrDefaultAsync(
                s => s.SlotId == request.SlotId
                    && s.Doctor.VerificationStatus == VerificationStatuses.Verified
                    && s.Doctor.User.IsActive,
                cancellationToken)
            ?? throw new NotFoundException("The slot was not found.");

        if (slot.SlotDate.ToDateTime(slot.StartTime) <= ClinicClock.Now)
        {
            throw new BadRequestException("This slot is in the past.", "SLOT_IN_PAST");
        }

        if (slot.IsBooked || await uow.Appointments.AnyAsync(
                a => a.SlotId == slot.SlotId && a.Status != AppointmentStatuses.Cancelled, cancellationToken))
        {
            throw SlotAlreadyBooked();
        }

        if (await uow.Appointments.AnyAsync(
                a => a.PatientId == patientId
                    && a.Status == AppointmentStatuses.Scheduled
                    && a.Slot.SlotDate == slot.SlotDate
                    && a.Slot.StartTime < slot.EndTime
                    && a.Slot.EndTime > slot.StartTime,
                cancellationToken))
        {
            throw new ConflictException("You already have an appointment at this time.", "PATIENT_TIME_CONFLICT");
        }

        var appointment = new Appointment
        {
            PatientId = patientId,
            DoctorId = slot.DoctorId,
            SlotId = slot.SlotId,
            Type = request.Type,
            Status = AppointmentStatuses.Scheduled,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim()
        };

        slot.IsBooked = true;
        await uow.Appointments.AddAsync(appointment, cancellationToken);

        try
        {
            // One SaveChanges is one transaction: both rows are saved or none.
            await uow.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            // Two patients can pass the check above together; the unique index lets only one in.
            throw SlotAlreadyBooked();
        }

        return await LoadAsync(appointment.AppointmentId, cancellationToken);
    }

    public async Task<PagedResult<AppointmentDto>> GetOwnAsync(
        string role, int profileId, AppointmentListRequest request, CancellationToken cancellationToken = default)
    {
        var query = Own(role, profileId);

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        if (request.From is DateOnly from)
        {
            query = query.Where(a => a.Slot.SlotDate >= from);
        }

        if (request.To is DateOnly to)
        {
            query = query.Where(a => a.Slot.SlotDate <= to);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.Slot.SlotDate)
            .ThenByDescending(a => a.Slot.StartTime)
            .ThenByDescending(a => a.AppointmentId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ToDto)
            .ToListAsync(cancellationToken);

        return PagedResult<AppointmentDto>.Create(items, request.Page, request.PageSize, totalCount);
    }

    public async Task<AppointmentDto> GetOwnByIdAsync(
        string role, int profileId, int appointmentId, CancellationToken cancellationToken = default)
    {
        // Someone else's appointment looks the same as a missing one.
        return await Own(role, profileId)
            .Where(a => a.AppointmentId == appointmentId)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("The appointment was not found.");
    }

    public async Task<AppointmentDto> CancelAsync(
        string role, int profileId, int appointmentId, CancellationToken cancellationToken = default)
    {
        var appointment = await GetOwnByIdAsync(role, profileId, appointmentId, cancellationToken);

        if (appointment.Date.ToDateTime(appointment.StartTime) <= ClinicClock.Now)
        {
            throw new BadRequestException("A past appointment cannot be cancelled.", "APPOINTMENT_IN_PAST");
        }

        await uow.ExecuteInTransactionAsync(async () =>
        {
            await ChangeStatusAsync(appointmentId, AppointmentStatuses.Cancelled, cancellationToken);

            await uow.DoctorAvailabilities.Query()
                .Where(s => s.SlotId == appointment.SlotId)
                .ExecuteUpdateAsync(set => set.SetProperty(s => s.IsBooked, false), cancellationToken);
        });

        return await LoadAsync(appointmentId, cancellationToken);
    }

    public async Task<AppointmentDto> UpdateStatusAsync(
        int doctorId, int appointmentId, string status, CancellationToken cancellationToken = default)
    {
        var appointment = await GetOwnByIdAsync(Roles.Doctor, doctorId, appointmentId, cancellationToken);

        if (appointment.Date.ToDateTime(appointment.StartTime) > ClinicClock.Now)
        {
            throw new BadRequestException("The appointment has not started yet.", "APPOINTMENT_NOT_STARTED");
        }

        await ChangeStatusAsync(appointmentId, status, cancellationToken);

        return await LoadAsync(appointmentId, cancellationToken);
    }

    /// <summary>
    /// Changes the status only while it is still Scheduled, in a single UPDATE, so two
    /// requests at the same time cannot both succeed.
    /// </summary>
    private async Task ChangeStatusAsync(int appointmentId, string status, CancellationToken cancellationToken)
    {
        var changed = await uow.Appointments.Query()
            .Where(a => a.AppointmentId == appointmentId && a.Status == AppointmentStatuses.Scheduled)
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.Status, status), cancellationToken);

        if (changed == 0)
        {
            throw new ConflictException(
                "Only scheduled appointments can be changed.", "APPOINTMENT_NOT_SCHEDULED");
        }
    }

    private IQueryable<Appointment> Own(string role, int profileId) => role switch
    {
        Roles.Patient => uow.Appointments.Query().AsNoTracking().Where(a => a.PatientId == profileId),
        Roles.Doctor => uow.Appointments.Query().AsNoTracking().Where(a => a.DoctorId == profileId),
        _ => throw new ForbiddenException()
    };

    private Task<AppointmentDto> LoadAsync(int appointmentId, CancellationToken cancellationToken) =>
        uow.Appointments.Query()
            .AsNoTracking()
            .Where(a => a.AppointmentId == appointmentId)
            .Select(ToDto)
            .FirstAsync(cancellationToken);

    private static ConflictException SlotAlreadyBooked() =>
        new("This slot is already booked.", "SLOT_ALREADY_BOOKED");
}
