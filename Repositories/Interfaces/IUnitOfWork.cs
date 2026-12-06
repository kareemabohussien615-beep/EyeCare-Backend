using EyeCare.Api.Models;

namespace EyeCare.Api.Repositories.Interfaces;

/// <summary>
/// Groups the repositories used by one business operation and exposes a single
/// SaveChanges call so related changes are committed together.
/// </summary>
public interface IUnitOfWork
{
    IRepository<User> Users { get; }

    IRepository<Patient> Patients { get; }

    IRepository<Doctor> Doctors { get; }

    IRepository<Specialization> Specializations { get; }

    IRepository<Appointment> Appointments { get; }

    IRepository<DoctorAvailability> DoctorAvailabilities { get; }

    IRepository<EyeImage> EyeImages { get; }

    IRepository<AIResult> AIResults { get; }

    IRepository<DoctorReview> DoctorReviews { get; }

    IRepository<Prescription> Prescriptions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
