using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Pharmacies;
using EyeCare.Api.Services.Pharmacies;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

[ApiController]
[Route("api/v1")]
public class PharmaciesController(IPharmacyService pharmacies, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Verified pharmacies, filtered by name, location or delivery.</summary>
    [HttpGet("pharmacies")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<PagedResult<PharmacyDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] PharmacySearchRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PharmacyDto>>.Ok(await pharmacies.SearchPharmaciesAsync(request, cancellationToken)));

    /// <summary>Medicines by name, with the lowest price available now.</summary>
    [HttpGet("medicines")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<PagedResult<MedicineDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Medicines([FromQuery] MedicineSearchRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<MedicineDto>>.Ok(await pharmacies.SearchMedicinesAsync(request, cancellationToken)));

    /// <summary>Compare a medicine's price between pharmacies, cheapest first.</summary>
    [HttpGet("medicines/{id:int}/pharmacies")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MedicineOfferDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Offers(int id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyList<MedicineOfferDto>>.Ok(await pharmacies.GetOffersAsync(id, cancellationToken)));

    /// <summary>Orders of the signed-in pharmacist's pharmacy.</summary>
    [HttpGet("pharmacies/me/orders")]
    [Authorize(Policy = PolicyNames.PharmacistOnly)]
    [ProducesResponseType<ApiResponse<PagedResult<OrderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Orders([FromQuery] OrderListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<OrderDto>>.Ok(
            await pharmacies.GetPharmacyOrdersAsync(currentUser.ProfileId, request, cancellationToken)));

    /// <summary>Stock of the signed-in pharmacist's pharmacy, lowest first. ?maxQuantity=20 shows what is running out.</summary>
    [HttpGet("pharmacies/me/stock")]
    [Authorize(Policy = PolicyNames.PharmacistOnly)]
    [ProducesResponseType<ApiResponse<PagedResult<StockDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Stock([FromQuery] StockRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<StockDto>>.Ok(
            await pharmacies.GetStockAsync(currentUser.ProfileId, request, cancellationToken)));
}
