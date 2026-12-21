namespace EyeCare.Api.Extensions;

/// <summary>
/// Binding convention for strongly-typed options: bind the section, validate data annotations
/// and fail fast at startup when the configuration is invalid.
/// </summary>
public static class OptionsExtensions
{
    public static IServiceCollection AddValidatedOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
        where TOptions : class
    {
        services.AddOptions<TOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
