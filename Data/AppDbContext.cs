using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Patient> Patients => Set<Patient>();

    public DbSet<Doctor> Doctors => Set<Doctor>();

    public DbSet<Specialization> Specializations => Set<Specialization>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    public DbSet<DoctorAvailability> DoctorAvailabilities => Set<DoctorAvailability>();

    public DbSet<EyeImage> EyeImages => Set<EyeImage>();

    public DbSet<AIResult> AIResults => Set<AIResult>();

    public DbSet<DoctorReview> DoctorReviews => Set<DoctorReview>();

    public DbSet<Prescription> Prescriptions => Set<Prescription>();

    public DbSet<Admin> Admins => Set<Admin>();

    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    public DbSet<SymptomCheck> SymptomChecks => Set<SymptomCheck>();

    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();

    public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();

    public DbSet<Pharmacist> Pharmacists => Set<Pharmacist>();

    public DbSet<Medicine> Medicines => Set<Medicine>();

    public DbSet<PharmacyMedicine> PharmacyMedicines => Set<PharmacyMedicine>();

    public DbSet<MedicineOrder> MedicineOrders => Set<MedicineOrder>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Picks up every IEntityTypeConfiguration<T> in Data/Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}