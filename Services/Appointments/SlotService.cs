using System.Linq.Expressions;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Time;
using EyeCare.Api.DTOs.Appointments;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Appointments;

public sealed class SlotService(IUnitOfWork uow) : ISlotService
{
    private const int DefaultRangeDays = 30;
    private const int MaxRangeDays = 90;

    private static readonly Expression<Func<DoctorAvailability, SlotDto>> ToDto = s => new SlotDto(
        s.SlotId,
        s.SlotDate,
        s.StartTime,
        s.EndTime,
        s.IsBooked || s.Appointments.Any(a => a.Status != AppointmentStatuses.Cancelled));

    public async Task<IReadOnlyList<SlotDto>> GetFreeSlotsAsync(
        int doctorId, SlotRangeRequest range, CancellationToken cancellationToken = default)
    {
        var doctorIsVisible = await uow.Doctors.AnyAsync(
            d => d.DoctorId == doctorId && d.VerificationStatus == VerificationStatuses.Verified && d.User.IsActive,
            cancellationToken);

        if (!doctorIsVisible)
        {
            throw new NotFoundException("The doctor was not found.");
        }

        var now = ClinicClock.Now;
        var today = DateOnly.FromDateTime(now);
        var time = TimeOnly.FromDateTime(now);

        return await InRange(doctorId, range)
            .Where(s => s.SlotDate > today || (s.SlotDate == today && s.StartTime > time))
            .Where(s => !s.IsBooked && !s.Appointments.Any(a => a.Status != AppointmentStatuses.Cancelled))
            .Select(ToDto)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SlotDto>> GetOwnSlotsAsync(
        int doctorId, SlotRangeRequest range, CancellationToken cancellationToken = default)
    {
        return await InRange(doctorId, range).Select(ToDto).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SlotDto>> CreateSlotsAsync(
        int doctorId, CreateSlotsRequest request, CancellationToken cancellationToken = default)
    {
        var now = ClinicClock.Now;

        if (request.Date.ToDateTime(request.StartTime) <= now)
        {
            throw new BadRequestException("Slots must be in the future.");
        }

        if (request.Date > DateOnly.FromDateTime(now).AddDays(MaxRangeDays))
        {
            throw new BadRequestException($"Slots can be added up to {MaxRangeDays} days ahead.");
        }

        if (!await uow.Doctors.AnyAsync(
                d => d.DoctorId == doctorId && d.VerificationStatus == VerificationStatuses.Verified,
                cancellationToken))
        {
            throw new ForbiddenException("An admin must verify your account first.", "DOCTOR_NOT_VERIFIED");
        }

        if (await uow.DoctorAvailabilities.AnyAsync(
                s => s.DoctorId == doctorId
                    && s.SlotDate == request.Date
                    && s.StartTime < request.EndTime
                    && s.EndTime > request.StartTime,
                cancellationToken))
        {
            throw SlotsOverlap();
        }

        var slots = new List<DoctorAvailability>();
        var count = (int)(request.EndTime - request.StartTime).TotalMinutes / request.SlotMinutes;

        for (var i = 0; i < count; i++)
        {
            var slot = new DoctorAvailability
            {
                DoctorId = doctorId,
                SlotDate = request.Date,
                StartTime = request.StartTime.AddMinutes(i * request.SlotMinutes),
                EndTime = request.StartTime.AddMinutes((i + 1) * request.SlotMinutes)
            };
            slots.Add(slot);
            await uow.DoctorAvailabilities.AddAsync(slot, cancellationToken);
        }

        try
        {
            await uow.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            throw SlotsOverlap();
        }

        return slots.Select(s => new SlotDto(s.SlotId, s.SlotDate, s.StartTime, s.EndTime, false)).ToList();
    }

    public async Task DeleteSlotAsync(int doctorId, int slotId, CancellationToken cancellationToken = default)
    {
        var slot = await uow.DoctorAvailabilities.Query()
            .FirstOrDefaultAsync(s => s.SlotId == slotId && s.DoctorId == doctorId, cancellationToken)
            ?? throw new NotFoundException("The slot was not found.");

        if (await uow.Appointments.AnyAsync(a => a.SlotId == slotId, cancellationToken))
        {
            throw SlotInUse();
        }

        uow.DoctorAvailabilities.Remove(slot);

        try
        {
            await uow.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.IsConstraintViolation())
        {
            // A patient booked it between the check and the delete.
            throw SlotInUse();
        }
    }

    private IQueryable<DoctorAvailability> InRange(int doctorId, SlotRangeRequest range)
    {
        var from = range.From ?? range.To ?? DateOnly.FromDateTime(ClinicClock.Now);
        var to = range.To ?? DateOnly.FromDayNumber(
            Math.Min(from.DayNumber + DefaultRangeDays, DateOnly.MaxValue.DayNumber));

        if (to.DayNumber - from.DayNumber > MaxRangeDays)
        {
            throw new BadRequestException($"The date range must not exceed {MaxRangeDays} days.");
        }

        return uow.DoctorAvailabilities.Query()
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId && s.SlotDate >= from && s.SlotDate <= to)
            .OrderBy(s => s.SlotDate)
            .ThenBy(s => s.StartTime);
    }

    private static ConflictException SlotsOverlap() =>
        new("You already have slots in this period.", "SLOTS_OVERLAP");

    private static ConflictException SlotInUse() =>
        new("The slot has appointments and cannot be deleted.", "SLOT_IN_USE");
}
