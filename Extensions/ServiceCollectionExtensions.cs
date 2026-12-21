using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Data;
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
        // ===== Mahmoud — Foundation (M1 / M2 / M3) =====
        services.AddControllers();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            // Client-error results (NotFound(), 415, ...) must fall through to
            // UseStatusCodePages so they are written as the unified envelope,
            // never as ASP.NET Core ProblemDetails.
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = ValidationProblemFactory.Create;
        });

        services.AddHttpContextAccessor();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        // Required by UseExceptionHandler() in .NET 10 to satisfy the middleware check.
        // GlobalExceptionHandler handles every exception, so the fallback is never used.
        services.AddProblemDetails();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        // ===== End Mahmoud =====

        // ===== Kareem — Authentication (K1 - K3) =====
        // Kareem: add your service registrations here.
        // ===== End Kareem =====

        // ===== Asmaa — Roles and Account Management (A1 - A3) =====
        // Asmaa: add your service registrations here.
        // ===== End Asmaa =====

        return services;
    }
}
