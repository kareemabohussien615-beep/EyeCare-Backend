using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Data;
using EyeCare.Api.Filters;
using EyeCare.Api.Options;
using EyeCare.Api.Repositories.Implementations;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Implementations;
using EyeCare.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ===== Mahmoud — Foundation (M1 / M2 / M3) =====
        services.AddControllers(options =>
            {
                options.Filters.AddService<ValidationFilter>();
            })
            .AddJsonOptions(options => ConfigureJsonOptions(options.JsonSerializerOptions));
        services.ConfigureHttpJsonOptions(options => ConfigureJsonOptions(options.SerializerOptions));

        services.Configure<ApiBehaviorOptions>(options =>
        {
            // Client-error results (NotFound(), 415, ...) must fall through to
            // UseStatusCodePages so they are written as the unified envelope,
            // never as ASP.NET Core ProblemDetails.
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = ValidationProblemFactory.Create;
        });

        services.AddScoped<ValidationFilter>();
        services.AddValidatorsFromAssemblyContaining<AppDbContext>();

        services.AddHttpContextAccessor();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        // Required by UseExceptionHandler() in .NET 10 to satisfy the middleware check.
        // GlobalExceptionHandler handles every exception, so the fallback is never used.
        services.AddProblemDetails();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // M2: options binding, email abstraction, rate limiting, CORS and health checks.
        services.AddValidatedOptions<EmailSettings>(configuration, EmailSettings.SectionName);
        services.AddValidatedOptions<AppSettings>(configuration, AppSettings.SectionName);
        services.AddScoped<IEmailSender, LoggingEmailSender>();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicies.Auth, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            options.OnRejected = OnRateLimitRejectedAsync;
        });

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicies.Default, policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins);
                }

                policy.AllowAnyHeader().AllowAnyMethod();
            });
        });

        services.AddHealthChecks();
        // ===== End Mahmoud =====

        // ===== Kareem — Authentication (K1 - K3) =====
        // Kareem: add your service registrations here.
        // ===== End Kareem =====

        // ===== Asmaa — Roles and Account Management (A1 - A3) =====
        // Asmaa: add your service registrations here.
        // ===== End Asmaa =====

        return services;
    }

    private static void ConfigureJsonOptions(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = true;
        options.DefaultIgnoreCondition = JsonIgnoreCondition.Never;

        if (!options.Converters.Any(converter => converter is JsonStringEnumConverter))
        {
            options.Converters.Add(new JsonStringEnumConverter());
        }
    }

    private static async ValueTask OnRateLimitRejectedAsync(
        OnRejectedContext context,
        CancellationToken cancellationToken)
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers["Retry-After"] =
                ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }

        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

        var response = ApiResponse<object>.Fail(
            "TOO_MANY_REQUESTS",
            "Too many requests. Please try again later.");

        await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken: cancellationToken);
    }
}
