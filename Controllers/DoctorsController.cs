using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Doctors;
using EyeCare.Api.Services.Doctors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1")]
public class DoctorsController(IDoctorService doctorService) : ControllerBase
{
    /// <summary>Search verified doctors by name, city and specialization, page by page.</summary>
    [HttpGet("doctors")]
    [ProducesResponseType<ApiResponse<PagedResult<DoctorDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] DoctorSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await doctorService.SearchAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<DoctorDto>>.Ok(result));
    }

    /// <summary>One verified doctor.</summary>
    [HttpGet("doctors/{id:int}")]
    [ProducesResponseType<ApiResponse<DoctorDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await doctorService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<DoctorDto>.Ok(result));
    }

    /// <summary>All specializations, for search filters and the doctor registration form.</summary>
    [HttpGet("specializations")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SpecializationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSpecializations(CancellationToken cancellationToken)
    {
        var result = await doctorService.GetSpecializationsAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<SpecializationDto>>.Ok(result));
    }
}
