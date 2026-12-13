namespace EyeCare.Api.Common.Constants;

/// <summary>
/// Names of the rate-limiting policies registered by the API.
/// </summary>
public static class RateLimitPolicies
{
    /// <summary>
    /// Applied to authentication endpoints: 5 requests per minute per client IP.
    /// </summary>
    public const string Auth = "auth";
}
