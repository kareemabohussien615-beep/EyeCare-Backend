using EyeCare.Api.Common.Responses;
using EyeCare.Api.Data;
using EyeCare.Api.Middleware;
using EyeCare.Api.Repositories.Implementations;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ------------------------------------------------------------------
        // M1 - Mahmoud: responses, exceptions and global error handling.
        // ------------------------------------------------------------------
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHttpContextAccessor();
        services.AddControllers();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.Configure<ApiBehaviorOptions>(ConfigureApiBehavior);

        // ------------------------------------------------------------------
        // M2 - Mahmoud: FluentValidation, options, rate limiting, CORS, health.
        // ------------------------------------------------------------------

        // ------------------------------------------------------------------
        // K1/K2/K3 - Kareem: authentication and account services.
        // ------------------------------------------------------------------

        // ------------------------------------------------------------------
        // A1/A2/A3 - Asmaa: authorization, current user and admin services.
        // ------------------------------------------------------------------

        return services;
    }

    /// <summary>
    /// Model-binding and JSON deserialization failures return the same
    /// VALIDATION_ERROR envelope used by the rest of the API.
    /// </summary>
    private static void ConfigureApiBehavior(ApiBehaviorOptions options)
    {
        // Keep ASP.NET Core from emitting ProblemDetails for client errors (404, 415, ...);
        // those empty-body responses are formatted by UseStatusCodePages instead.
        options.SuppressMapClientErrors = true;

        options.InvalidModelStateResponseFactory = context =>
        {
            var parameterNames = context.ActionDescriptor.Parameters
                .Select(parameter => parameter.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var entries = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToList();

            // When a body fails to deserialize, ModelState also contains an entry for the
            // action parameter itself ("The request field is required.") next to the real
            // field errors. Keep it only when it is the sole error.
            var hasFieldErrors = entries.Any(entry => !parameterNames.Contains(entry.Key));
            var relevantEntries = hasFieldErrors
                ? entries.Where(entry => !parameterNames.Contains(entry.Key))
                : entries;

            var errors = relevantEntries
                .SelectMany(entry => entry.Value!.Errors.Select(error => new ApiError
                {
                    Field = NormalizeFieldName(entry.Key),
                    Message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The value is invalid."
                        : error.ErrorMessage
                }))
                .ToList();

            var response = ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed", errors);

            return new BadRequestObjectResult(response);
        };
    }

    private static string NormalizeFieldName(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        // JSON deserialization errors use JSON paths such as "$" or "$.email".
        var field = key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : key;

        if (field is "$" or "")
        {
            return string.Empty;
        }

        return string.Join(
            '.',
            field
                .Split('.', StringSplitOptions.RemoveEmptyEntries)
                .Select(segment => segment.Length == 0
                    ? segment
                    : char.ToLowerInvariant(segment[0]) + segment[1..]));
    }
}
