using EyeCare.Api.Common.Constants;

namespace EyeCare.Api.Models;

public class Pharmacy : BaseEntity
{
    public int PharmacyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool DeliveryService { get; set; }
    public string WorkingHours { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = VerificationStatuses.Pending;
}