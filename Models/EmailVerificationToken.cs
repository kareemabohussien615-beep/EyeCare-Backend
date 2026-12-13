namespace EyeCare.Api.Models;

/// <summary>
/// One-time token sent to a user to verify ownership of an email address.
/// Only the hash of the token is persisted.
/// </summary>
public class EmailVerificationToken : BaseEntity
{
    public int TokenId { get; set; }

    public int UserId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UsedAt { get; set; }

    public User User { get; set; } = null!;
}
