namespace EyeCare.Api.Models;

/// <summary>
/// A refresh token issued to a user. Tokens are rotated: a revoked token can
/// point at the hash of the token that replaced it. Only hashes are persisted.
/// </summary>
public class RefreshToken : BaseEntity
{
    public int RefreshTokenId { get; set; }

    public int UserId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? RevokedAt { get; set; }

    public string? ReplacedByTokenHash { get; set; }

    public User User { get; set; } = null!;
}
