namespace EyeCare.Api.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
    {
        // Mahmoud (M2): add the Bearer security scheme and optional Scalar UI here.
        services.AddOpenApi();

        return services;
    }
}
