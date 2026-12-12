namespace EyeCare.Api.Models;

public class Admin : BaseEntity
{
    public int AdminId { get; set; }
    public int UserId { get; set; }
    public bool CanManageUsers { get; set; }
    public bool CanManageDoctors { get; set; }
    public bool CanManagePharmacies { get; set; }
    public bool CanMonitorActivity { get; set; }

    public User User { get; set; } = null!;
}