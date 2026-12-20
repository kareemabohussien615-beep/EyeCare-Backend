using System.Linq.Expressions;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Pharmacies;
using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Pharmacies;

public sealed class PharmacyService(IUnitOfWork uow) : IPharmacyService
{
    public Task<PagedResult<PharmacyDto>> SearchPharmaciesAsync(
        PharmacySearchRequest request, CancellationToken cancellationToken = default)
    {
        var offers = Offers();
        var query = uow.Pharmacies.Query().AsNoTracking()
            .Where(p => p.VerificationStatus == VerificationStatuses.Verified);

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var name = request.Name.Trim();
            query = query.Where(p => p.Name.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(request.Location))
        {
            var location = request.Location.Trim();
            query = query.Where(p => p.Location.Contains(location));
        }

        if (request.Delivery is bool delivery)
        {
            query = query.Where(p => p.DeliveryService == delivery);
        }

        return query
            .OrderBy(p => p.Name).ThenBy(p => p.PharmacyId)
            .Select(p => new PharmacyDto(
                p.PharmacyId, p.Name, p.Location, p.Phone, p.DeliveryService, p.WorkingHours,
                offers.Count(o => o.PharmacyId == p.PharmacyId)))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public Task<PagedResult<MedicineDto>> SearchMedicinesAsync(
        MedicineSearchRequest request, CancellationToken cancellationToken = default)
    {
        var offers = Offers();
        var query = uow.Medicines.Query().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var name = request.Name.Trim();
            query = query.Where(m => m.Name.Contains(name));
        }

        if (request.RequiresPrescription is bool requiresPrescription)
        {
            query = query.Where(m => m.RequiresPrescription == requiresPrescription);
        }

        return query
            .OrderBy(m => m.Name).ThenBy(m => m.MedicineId)
            .Select(m => new MedicineDto(
                m.MedicineId, m.Name, m.Description, m.DosageForm, m.RequiresPrescription,
                offers.Where(o => o.MedicineId == m.MedicineId).Min(o => (decimal?)o.Price)))
            .ToPagedResultAsync(request, cancellationToken);
    }

    public async Task<IReadOnlyList<MedicineOfferDto>> GetOffersAsync(
        int medicineId, CancellationToken cancellationToken = default)
    {
        if (!await uow.Medicines.AnyAsync(m => m.MedicineId == medicineId, cancellationToken))
        {
            throw new NotFoundException("The medicine was not found.");
        }

        return await Offers()
            .Where(o => o.MedicineId == medicineId)
            .OrderBy(o => o.Price).ThenBy(o => o.PharmacyId)
            .Select(o => new MedicineOfferDto(
                o.PharmacyId, o.Pharmacy.Name, o.Pharmacy.Location, o.Pharmacy.DeliveryService, o.Price, o.StockQuantity))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrescriptionOffersDto>> GetPrescriptionOffersAsync(
        int patientId, int prescriptionId, CancellationToken cancellationToken = default)
    {
        if (!await uow.Prescriptions.AnyAsync(
                p => p.PrescriptionId == prescriptionId && p.PatientId == patientId, cancellationToken))
        {
            throw new NotFoundException("The prescription was not found.");
        }

        var offers = Offers();

        // Prescription items keep the medicine's name, so the link is by name.
        return await uow.PrescriptionItems.Query().AsNoTracking()
            .Where(i => i.PrescriptionId == prescriptionId)
            .OrderBy(i => i.ItemNo)
            .Select(i => new PrescriptionOffersDto(
                i.MedicineName,
                offers.Where(o => o.Medicine.Name == i.MedicineName)
                    .OrderBy(o => o.Price).ThenBy(o => o.PharmacyId)
                    .Select(o => new MedicineOfferDto(
                        o.PharmacyId, o.Pharmacy.Name, o.Pharmacy.Location, o.Pharmacy.DeliveryService, o.Price, o.StockQuantity))
                    .ToList()))
            .ToListAsync(cancellationToken);
    }

    public Task<PagedResult<OrderDto>> GetPatientOrdersAsync(
        int patientId, OrderListRequest request, CancellationToken cancellationToken = default) =>
        GetOrdersAsync(o => o.PatientId == patientId, request, cancellationToken);

    public async Task<PagedResult<OrderDto>> GetPharmacyOrdersAsync(
        int pharmacistId, OrderListRequest request, CancellationToken cancellationToken = default)
    {
        var pharmacyId = await GetPharmacyIdAsync(pharmacistId, cancellationToken);
        return await GetOrdersAsync(o => o.PharmacyId == pharmacyId, request, cancellationToken);
    }

    public async Task<PagedResult<StockDto>> GetStockAsync(
        int pharmacistId, StockRequest request, CancellationToken cancellationToken = default)
    {
        var pharmacyId = await GetPharmacyIdAsync(pharmacistId, cancellationToken);

        return await uow.PharmacyMedicines.Query().AsNoTracking()
            .Where(s => s.PharmacyId == pharmacyId
                && (request.MaxQuantity == null || s.StockQuantity <= request.MaxQuantity))
            .OrderBy(s => s.StockQuantity).ThenBy(s => s.MedicineId)
            .Select(s => new StockDto(
                s.MedicineId, s.Medicine.Name, s.Medicine.DosageForm, s.Price, s.StockQuantity, s.Availability))
            .ToPagedResultAsync(request, cancellationToken);
    }

    private Task<PagedResult<OrderDto>> GetOrdersAsync(
        Expression<Func<MedicineOrder, bool>> owner, OrderListRequest request, CancellationToken cancellationToken)
    {
        var items = uow.OrderItems.Query();

        return uow.MedicineOrders.Query().AsNoTracking()
            .Where(owner)
            .Where(o => request.Status == null || o.Status == request.Status)
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId)
            .Select(o => new OrderDto(
                o.OrderId, o.OrderDate, o.Status, o.DeliveryOption, o.TotalPrice, o.PrescriptionId,
                o.PharmacyId, o.Pharmacy.Name, o.PatientId, o.Patient.FullName,
                items.Where(i => i.OrderId == o.OrderId)
                    .OrderBy(i => i.MedicineId)
                    .Select(i => new OrderItemDto(i.MedicineId, i.Medicine.Name, i.Quantity, i.UnitPrice))
                    .ToList()))
            .ToPagedResultAsync(request, cancellationToken);
    }

    private async Task<int> GetPharmacyIdAsync(int pharmacistId, CancellationToken cancellationToken)
    {
        var pharmacist = await uow.Pharmacists.FirstOrDefaultAsync(p => p.PharmacistId == pharmacistId, cancellationToken)
            ?? throw new NotFoundException("The pharmacist was not found.");
        return pharmacist.PharmacyId;
    }

    /// <summary>Medicines a patient can buy now: in stock, at a verified pharmacy.</summary>
    private IQueryable<PharmacyMedicine> Offers() =>
        uow.PharmacyMedicines.Query().AsNoTracking()
            .Where(o => o.Availability
                && o.StockQuantity > 0
                && o.Pharmacy.VerificationStatus == VerificationStatuses.Verified);
}
