using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EyeCare.Api.Common.Responses;

public static class HealthCheckResponseWriter
{
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        var entries = report.Entries.ToDictionary(
            entry => entry.Key,
            entry => (object?)new Dictionary<string, object?>
            {
                ["status"] = entry.Value.Status.ToString(),
                ["durationMs"] = entry.Value.Duration.TotalMilliseconds
            });

        var data = new Dictionary<string, object?>
        {
            ["status"] = report.Status.ToString(),
            ["checks"] = entries
        };

        ApiResponse<object> response = report.Status == HealthStatus.Healthy
            ? ApiResponse<object>.Ok(data, "Healthy")
            : ApiResponse<object>.Fail("UNHEALTHY", "Service is unhealthy");

        return context.Response.WriteAsJsonAsync(response);
    }
}
