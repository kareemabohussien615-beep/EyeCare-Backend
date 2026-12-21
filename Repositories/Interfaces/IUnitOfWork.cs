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

    IRepository<Admin> Admins { get; }

    IRepository<Pharmacist> Pharmacists { get; }

    IRepository<Pharmacy> Pharmacies { get; }

    IRepository<PasswordResetToken> PasswordResetTokens { get; }

    IRepository<EmailVerificationToken> EmailVerificationTokens { get; }

    IRepository<Notification> Notifications { get; }

    IRepository<ActivityLog> ActivityLogs { get; }

    IRepository<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs the operation inside a database transaction, saves pending changes and commits.
    /// Rolls back if the operation or save fails. Joins the current transaction when one
    /// is already active.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<Task> operation);
}
