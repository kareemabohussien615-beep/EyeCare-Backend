using EyeCare.Api.Common.Constants;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PharmacyConfiguration : IEntityTypeConfiguration<Pharmacy>
{
    public void Configure(EntityTypeBuilder<Pharmacy> builder)
    {
        builder.HasKey(p => p.PharmacyId);

        builder.HasData(
            new Pharmacy { PharmacyId = 1, Name = "El Ezaby Pharmacy", Location = "Shibin El Kom", Phone = "01000000001", DeliveryService = true, WorkingHours = "24 Hours", VerificationStatus = VerificationStatuses.Verified },
            new Pharmacy { PharmacyId = 2, Name = "Seif Pharmacy", Location = "Cairo", Phone = "01000000002", DeliveryService = true, WorkingHours = "9 AM - 12 AM", VerificationStatus = VerificationStatuses.Verified },
            new Pharmacy { PharmacyId = 3, Name = "El Shifa Pharmacy", Location = "Tanta", Phone = "01000000003", DeliveryService = false, WorkingHours = "10 AM - 10 PM", VerificationStatus = VerificationStatuses.Pending }
        );
    }
}