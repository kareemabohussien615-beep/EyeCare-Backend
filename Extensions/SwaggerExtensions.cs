namespace EyeCare.Api.Extensions;

public static class SwaggerExtensions
{
    /// <summary>
    /// M2 (Mahmoud) owns this method: OpenAPI document + Bearer security scheme
    /// (and optionally Scalar UI).
    /// </summary>
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
    {
        services.AddOpenApi();

        // M2 - Mahmoud: register the Bearer security scheme and docs UI here.

        return services;
    }
}
