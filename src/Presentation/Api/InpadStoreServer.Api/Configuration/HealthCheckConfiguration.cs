using InpadStoreServer.Api.Configuration.HelthChecks;
using InpadStoreServer.Common.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace InpadStoreServer.Api.Configuration;

/// <summary>
/// 
/// </summary>
public static class HealthCheckConfiguration
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<SelfHealthCheck>("InpadStoreServer.API");

        return services;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="app"></param>
    public static void UseAppHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health");

        app.MapHealthChecks("/health/detail", new HealthCheckOptions
        {
            ResponseWriter = HealthCheckHelper.WriteHealthCheckResponse,
            AllowCachingResponses = false
        });
    }
}