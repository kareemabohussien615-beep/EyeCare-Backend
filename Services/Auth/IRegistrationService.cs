using EyeCare.Api.DTOs.Auth;

namespace EyeCare.Api.Services.Auth;

public interface IRegistrationService
{
    Task<RegistrationResponse> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default);

    Task<RegistrationResponse> RegisterDoctorAsync(RegisterDoctorRequest request, CancellationToken cancellationToken = default);

    Task<RegistrationResponse> RegisterPharmacistAsync(RegisterPharmacistRequest request, CancellationToken cancellationToken = default);
}