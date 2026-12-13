using Microsoft.OpenApi;

namespace EyeCare.Api.Extensions;

public static class SwaggerExtensions
{
    private const string BearerSchemeName = "Bearer";

    /// <summary>
    /// M2 (Mahmoud) owns this method: OpenAPI document + Bearer security scheme.
    /// Scalar is mapped in Program.cs (Development only) and is automatically
    /// aware of the security scheme, so a token can be entered in its UI.
    /// </summary>
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??=
                    new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes[BearerSchemeName] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste a JWT access token. It is sent as: Authorization: Bearer {token}"
                };

                document.Security ??= new List<OpenApiSecurityRequirement>();
                document.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(BearerSchemeName, document)] = []
                });

                return Task.CompletedTask;
            });
        });

        return services;
    }
}
