namespace EyeCare.Api.Extensions;

public static class AuthorizationExtensions
{
    /// <summary>
    /// A1 (Asmaa) owns this method: role and permission policies go here.
    /// The base registration below keeps UseAuthorization() valid in the pipeline.
    /// </summary>
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization();

        // A1 - Asmaa: policies (DoctorOnly, PatientOnly, PharmacistOnly, verified-only, ...) go here.

        return services;
    }
}
