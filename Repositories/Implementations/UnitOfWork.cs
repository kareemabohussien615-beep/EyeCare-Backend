using EyeCare.Api.Data;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        Users = new Repository<User>(context);
        Patients = new Repository<Patient>(context);
        Doctors = new Repository<Doctor>(context);
        Specializations = new Repository<Specialization>(context);
        Appointments = new Repository<Appointment>(context);
        DoctorAvailabilities = new Repository<DoctorAvailability>(context);
        EyeImages = new Repository<EyeImage>(context);
        AIResults = new Repository<AIResult>(context);
        DoctorReviews = new Repository<DoctorReview>(context);
        Prescriptions = new Repository<Prescription>(context);
        Admins = new Repository<Admin>(context);
        Pharmacists = new Repository<Pharmacist>(context);
        Pharmacies = new Repository<Pharmacy>(context);
        PasswordResetTokens = new Repository<PasswordResetToken>(context);
        EmailVerificationTokens = new Repository<EmailVerificationToken>(context);
        Notifications = new Repository<Notification>(context);
        ActivityLogs = new Repository<ActivityLog>(context);
        RefreshTokens = new Repository<RefreshToken>(context);
    }

    public IRepository<User> Users { get; }

    public IRepository<Patient> Patients { get; }

    public IRepository<Doctor> Doctors { get; }

    public IRepository<Specialization> Specializations { get; }

    public IRepository<Appointment> Appointments { get; }

    public IRepository<DoctorAvailability> DoctorAvailabilities { get; }

    public IRepository<EyeImage> EyeImages { get; }

    public IRepository<AIResult> AIResults { get; }

    public IRepository<DoctorReview> DoctorReviews { get; }

    public IRepository<Prescription> Prescriptions { get; }

    public IRepository<Admin> Admins { get; }

    public IRepository<Pharmacist> Pharmacists { get; }

    public IRepository<Pharmacy> Pharmacies { get; }

    public IRepository<PasswordResetToken> PasswordResetTokens { get; }

    public IRepository<EmailVerificationToken> EmailVerificationTokens { get; }

    public IRepository<Notification> Notifications { get; }

    public IRepository<ActivityLog> ActivityLogs { get; }

    public IRepository<RefreshToken> RefreshTokens { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        if (_context.Database.CurrentTransaction is not null)
        {
            await operation();
            await _context.SaveChangesAsync();
            return;
        }

        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await operation();
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }
}
