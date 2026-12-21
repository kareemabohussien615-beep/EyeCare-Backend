namespace EyeCare.Api.Models;

public class EmailVerificationToken : BaseEntity
{
    public int EmailVerificationTokenId { get; set; }

    public int UserId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public User User { get; set; } = null!;
}
