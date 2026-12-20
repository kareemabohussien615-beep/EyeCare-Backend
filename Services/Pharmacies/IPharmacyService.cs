using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Pharmacies;

namespace EyeCare.Api.Services.Pharmacies;

public interface IPharmacyService
{
    Task<PagedResult<PharmacyDto>> SearchPharmaciesAsync(PharmacySearchRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<MedicineDto>> SearchMedicinesAsync(MedicineSearchRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MedicineOfferDto>> GetOffersAsync(int medicineId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrescriptionOffersDto>> GetPrescriptionOffersAsync(int patientId, int prescriptionId, CancellationToken cancellationToken = default);

    Task<PagedResult<OrderDto>> GetPatientOrdersAsync(int patientId, OrderListRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<OrderDto>> GetPharmacyOrdersAsync(int pharmacistId, OrderListRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<StockDto>> GetStockAsync(int pharmacistId, StockRequest request, CancellationToken cancellationToken = default);
}
