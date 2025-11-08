using System.Reflection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InpadStoreServer.Api.Configuration.HelthChecks;

/// <summary>
/// Self health check
/// </summary>
public class SelfHealthCheck : IHealthCheck
{
    /// <summary>
    /// CheckHealthAsync
    /// </summary>
    /// <param name="context"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var assembly = Assembly.Load("InpadStoreServer.Api");
        var versionNumber = assembly.GetName().Version;

        return Task.FromResult(HealthCheckResult.Healthy($"Build {versionNumber}"));
    }
}