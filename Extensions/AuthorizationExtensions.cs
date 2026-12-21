namespace EyeCare.Api.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        // Asmaa (A1): add the role and permission policies here.
        services.AddAuthorization();

        return services;
    }
}
