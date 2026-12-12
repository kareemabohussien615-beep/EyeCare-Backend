namespace EyeCare.Api.Models;

public class ActivityLog : BaseEntity
{
    public int LogId { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}