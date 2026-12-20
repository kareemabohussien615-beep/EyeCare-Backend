using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Responses;
using EyeCare.Api.Data;
using EyeCare.Api.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddJwtAuthentication();
builder.Services.AddAuthorizationPolicies();
builder.Services.AddSwaggerDocs();

var app = builder.Build();

ApiResponseContext.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

if (app.Environment.IsDevelopment())
{
    await DevDataSeeder.SeedAsync(app.Services);
    await DevSlotSeeder.SeedAsync(app.Services);
    await DevSampleDataSeeder.SeedAsync(app.Services);
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

app.UseRequestLogging();
app.UseApiExceptionHandling();
app.UseApiStatusCodePages();
app.UseHttpsRedirection();
app.UseCors(CorsPolicies.Frontend);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
