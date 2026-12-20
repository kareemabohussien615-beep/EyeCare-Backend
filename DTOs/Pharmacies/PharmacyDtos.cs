using System.ComponentModel.DataAnnotations;
using EyeCare.Api.Common.Responses;

namespace EyeCare.Api.DTOs.Pharmacies;

public sealed class PharmacySearchRequest : PageRequest
{
    [MaxLength(150)]
    public string? Name { get; init; }

    [MaxLength(150)]
    public string? Location { get; init; }

    public bool? Delivery { get; init; }
}

public sealed record PharmacyDto(
    int PharmacyId, string Name, string Location, string Phone, bool DeliveryService, string WorkingHours, int AvailableMedicines);

public sealed class MedicineSearchRequest : PageRequest
{
    [MaxLength(150)]
    public string? Name { get; init; }

    public bool? RequiresPrescription { get; init; }
}

/// <summary>LowestPrice is null when no verified pharmacy has the medicine now.</summary>
public sealed record MedicineDto(
    int MedicineId, string Name, string Description, string DosageForm, bool RequiresPrescription, decimal? LowestPrice);

/// <summary>Cheapest first.</summary>
public sealed record MedicineOfferDto(
    int PharmacyId, string PharmacyName, string Location, bool DeliveryService, decimal Price, int StockQuantity);

/// <summary>Where one medicine of a prescription can be bought. Empty when no pharmacy has it.</summary>
public sealed record PrescriptionOffersDto(string MedicineName, IReadOnlyList<MedicineOfferDto> Pharmacies);

public sealed class OrderListRequest : PageRequest
{
    [AllowedValues(null, "Pending", "Preparing", "Ready", "Delivered", "Cancelled",
        ErrorMessage = "Status must be Pending, Preparing, Ready, Delivered or Cancelled")]
    public string? Status { get; init; }
}

public sealed record OrderDto(
    int OrderId, DateTime OrderDate, string Status, string DeliveryOption, decimal TotalPrice, int? PrescriptionId,
    int PharmacyId, string PharmacyName, int PatientId, string PatientName, IReadOnlyList<OrderItemDto> Items);

public sealed record OrderItemDto(int MedicineId, string MedicineName, int Quantity, decimal UnitPrice)
{
    public decimal LineTotal => Quantity * UnitPrice;
}

public sealed class StockRequest : PageRequest
{
    /// <summary>Only medicines with this quantity or less, e.g. 20 for "running out".</summary>
    [Range(0, int.MaxValue)]
    public int? MaxQuantity { get; init; }
}

public sealed record StockDto(int MedicineId, string MedicineName, string DosageForm, decimal Price, int StockQuantity, bool Availability);
