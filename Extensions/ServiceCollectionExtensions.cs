using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Data;
using EyeCare.Api.Filters;
using EyeCare.Api.Middleware;
using EyeCare.Api.Options;
using EyeCare.Api.Repositories.Implementations;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Activity;
using EyeCare.Api.Services.Administration;
using EyeCare.Api.Services.Appointments;
using EyeCare.Api.Services.Auth;
using EyeCare.Api.Services.Doctors;
using EyeCare.Api.Services.Email;
using EyeCare.Api.Services.Pharmacies;
using EyeCare.Api.Services.Records;
using EyeCare.Api.Services.Reports;
using EyeCare.Api.Services.Security;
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
        // ------------------------------------------------------------------
        // M1 - Mahmoud: responses, exceptions and global error handling.
        // ------------------------------------------------------------------
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHttpContextAccessor();
        services.AddControllers(options => options.Filters.Add<ValidationFilter>())
            .AddJsonOptions(options => ConfigureJsonOptions(options.JsonSerializerOptions));
        services.ConfigureHttpJsonOptions(options => ConfigureJsonOptions(options.SerializerOptions));
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.Configure<ApiBehaviorOptions>(ConfigureApiBehavior);

        // ------------------------------------------------------------------
        // M2 - Mahmoud: FluentValidation, options, rate limiting, CORS, health.
        // ------------------------------------------------------------------
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddOptions<EmailSettings>()
            .Bind(configuration.GetSection(EmailSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<AppSettings>()
            .Bind(configuration.GetSection(AppSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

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
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        AutoReplenishment = true
                    }));
        });

        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicies.Frontend, policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins);
                }

                policy.AllowAnyHeader().AllowAnyMethod();
            });
        });

        services.AddHealthChecks();

        // ------------------------------------------------------------------
        // K1/K2/K3 - Kareem: authentication and account services.
        // ------------------------------------------------------------------
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailVerificationService, EmailVerificationService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IPasswordService, PasswordService>();

        // ------------------------------------------------------------------
        // Doctors and specializations: public search.
        // ------------------------------------------------------------------
        services.AddScoped<IDoctorService, DoctorService>();

        // ------------------------------------------------------------------
        // Doctor slots and appointments.
        // ------------------------------------------------------------------
        services.AddScoped<ISlotService, SlotService>();
        services.AddScoped<IAppointmentService, AppointmentService>();

        // ------------------------------------------------------------------
        // Read-only queries: reports, medical records, pharmacies.
        // ------------------------------------------------------------------
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IRecordService, RecordService>();
        services.AddScoped<IPharmacyService, PharmacyService>();

        // ------------------------------------------------------------------
        // Current user, admin management and activity log.
        // ------------------------------------------------------------------
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IActivityLogService, ActivityLogService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }

    /// <summary>
    /// Keeps MVC and HttpResponse.WriteAsJsonAsync serialization identical:
    /// camelCase properties, string enums and explicit nulls.
    /// </summary>
    private static void ConfigureJsonOptions(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        options.Converters.Add(new JsonStringEnumConverter());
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
                    Field = FieldNameNormalizer.Normalize(entry.Key),
                    Message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The value is invalid."
                        : error.ErrorMessage
                }))
                .ToList();

            var response = ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed", errors);

            return new BadRequestObjectResult(response);
        };
    }
}