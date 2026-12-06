using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.ToTable("Specializations");

        builder.HasKey(s => s.SpecializationId);

        builder.Property(s => s.SpecializationId).ValueGeneratedOnAdd();

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(s => s.Name)
            .IsUnique();

        builder.HasData(
            new Specialization { SpecializationId = 1, Name = "Retina" },
            new Specialization { SpecializationId = 2, Name = "Cornea" },
            new Specialization { SpecializationId = 3, Name = "Glaucoma" },
            new Specialization { SpecializationId = 4, Name = "Cataract" },
            new Specialization { SpecializationId = 5, Name = "Pediatric Ophthalmology" },
            new Specialization { SpecializationId = 6, Name = "General Ophthalmology" });
    }
}
