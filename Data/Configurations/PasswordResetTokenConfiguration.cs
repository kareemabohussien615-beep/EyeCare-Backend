using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.HasKey(t => t.TokenId);
        builder.Property(t => t.TokenHash).HasMaxLength(500);
        builder.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId);

        builder.HasData(
            new PasswordResetToken { TokenId = 1, UserId = 11, TokenHash = "test-token-hash-1", ExpiresAt = new DateTime(2026, 11, 10), UsedAt = new DateTime(2026, 11, 9) },
            new PasswordResetToken { TokenId = 2, UserId = 12, TokenHash = "test-token-hash-2", ExpiresAt = new DateTime(2026, 12, 1), UsedAt = null }
        );
    }
}