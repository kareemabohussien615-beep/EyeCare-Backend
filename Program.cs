using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Data;
using EyeCare.Api.Extensions;
using EyeCare.Api.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplicationServices(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration)
    .AddAuthorizationPolicies()
    .AddSwaggerDocs();

var app = builder.Build();

// ApiResponse<T> reads the trace id from the current HttpContext.
TraceContext.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var updatedUsers = await DevDataSeeder.SeedAsync(dbContext);
    app.Logger.LogInformation("DevDataSeeder updated {Count} user password hash(es).", updatedUsers);
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages(StatusCodePagesWriter.WriteAsync);
app.UseHttpsRedirection();
app.UseCors(CorsPolicies.Default);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = HealthCheckResponseWriter.WriteAsync
});
app.MapSwaggerDocs();

app.Run();
