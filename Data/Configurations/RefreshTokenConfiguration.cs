using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(t => t.RefreshTokenId);

        builder.Property(t => t.RefreshTokenId).ValueGeneratedOnAdd();

        builder.Property(t => t.TokenHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(t => t.TokenHash)
            .IsUnique();

        builder.Property(t => t.ReplacedByTokenHash)
            .HasMaxLength(500);

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
