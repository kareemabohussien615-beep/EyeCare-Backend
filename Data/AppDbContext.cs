using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Doctor> Doctors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Ahmed Ali", Specialty = "Retina" },
            new Doctor { Id = 2, Name = "Dr. Mona Hassan", Specialty = "Cornea" },
            new Doctor { Id = 3, Name = "Dr. Omar Samir", Specialty = "Glaucoma" },
            new Doctor { Id = 4, Name = "Dr. Sara Adel", Specialty = "Cataract" },
            new Doctor { Id = 5, Name = "Dr. Khaled Nabil", Specialty = "Pediatric Ophthalmology" },
            new Doctor { Id = 6, Name = "Dr. Heba Mostafa", Specialty = "Retina" },
            new Doctor { Id = 7, Name = "Dr. Youssef Tarek", Specialty = "Cornea" },
            new Doctor { Id = 8, Name = "Dr. Nada Ibrahim", Specialty = "Glaucoma" },
            new Doctor { Id = 9, Name = "Dr. Mahmoud Fathy", Specialty = "Cataract" },
            new Doctor { Id = 10, Name = "Dr. Rania Said", Specialty = "General Ophthalmology" }
        );
    }
}