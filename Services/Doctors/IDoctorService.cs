using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Doctors;

namespace EyeCare.Api.Services.Doctors;

public interface IDoctorService
{
    Task<PagedResult<DoctorDto>> SearchAsync(DoctorSearchRequest request, CancellationToken cancellationToken = default);

    Task<DoctorDto> GetByIdAsync(int doctorId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SpecializationDto>> GetSpecializationsAsync(CancellationToken cancellationToken = default);
}
