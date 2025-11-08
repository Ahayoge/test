using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InpadStoreServer.Common.HealthChecks;

public static class HealthCheckHelper
{
    public static async Task WriteHealthCheckResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        var healthCheckItems = report.Entries
            .Select(x => new HealthCheckItem(
                x.Value.Status.ToString(),
                x.Key,
                x.Value.Description ?? string.Empty,
                x.Value.Duration.TotalSeconds.ToString("0:0.00")));
        
        var response = new HealthCheck(
            report.Status.ToString(),
            healthCheckItems,
            report.TotalDuration.TotalSeconds.ToString("0:0.00"));

        await context.Response.WriteAsync(JsonSerializer.Serialize(response,
            new JsonSerializerOptions { WriteIndented = true }));
    }
}