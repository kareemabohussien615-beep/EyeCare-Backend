using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Time;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Data;

/// <summary>
/// Development only. The slots in the migrations have fixed dates that pass with time,
/// so when no free future slot is left this adds two a day for the next three days to
/// every verified doctor. Without it the mobile and frontend teams would see empty lists.
/// </summary>
public static class DevSlotSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var today = DateOnly.FromDateTime(ClinicClock.Now);

        if (await db.DoctorAvailabilities.AnyAsync(s => s.SlotDate > today && !s.IsBooked, cancellationToken))
        {
            return;
        }

        var doctorIds = await db.Doctors
            .Where(d => d.VerificationStatus == VerificationStatuses.Verified)
            .Select(d => d.DoctorId)
            .ToListAsync(cancellationToken);

        var busyDays = (await db.DoctorAvailabilities
                .Where(s => s.SlotDate > today)
                .Select(s => new { s.DoctorId, s.SlotDate })
                .ToListAsync(cancellationToken))
            .ToHashSet();

        foreach (var doctorId in doctorIds)
        {
            for (var day = 1; day <= 3; day++)
            {
                var date = today.AddDays(day);

                if (busyDays.Contains(new { DoctorId = doctorId, SlotDate = date }))
                {
                    continue;
                }

                db.DoctorAvailabilities.AddRange(
                    NewSlot(doctorId, date, new TimeOnly(17, 0)),
                    NewSlot(doctorId, date, new TimeOnly(17, 30)));
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static DoctorAvailability NewSlot(int doctorId, DateOnly date, TimeOnly start) => new()
    {
        DoctorId = doctorId,
        SlotDate = date,
        StartTime = start,
        EndTime = start.AddMinutes(30)
    };
}
