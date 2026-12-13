namespace EyeCare.Api.Extensions;

public static class AuthenticationExtensions
{
    /// <summary>
    /// K1 (Kareem) owns this method: add JwtBearer configuration and token
    /// validation here. The base registration below keeps UseAuthentication()
    /// valid in the pipeline until K1 is merged.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication();

        // K1 - Kareem: services.AddAuthentication(...).AddJwtBearer(...) goes here.

        return services;
    }
}
