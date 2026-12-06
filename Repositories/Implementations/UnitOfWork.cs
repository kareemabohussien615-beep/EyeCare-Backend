using EyeCare.Api.Data;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;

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

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
