using System.Threading.RateLimiting;
using InpadStoreServer.Common.Settings;
using InpadStoreServer.Services.Settings;

namespace InpadStoreServer.Api.Configuration.RateLimiting;

/// <summary>
/// Rate limiting configuration
/// </summary>
public static class RateLimitingConfiguration
{
    /// <summary>
    /// Add rate limiting policies
    /// </summary>
    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        var emailLimiterOptions = Settings.Load<EmailRateLimiterSettings>(EmailRateLimiterSettings.SectionName);
        
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(Policies.Fixed, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString(),
                    factory: _ => new FixedWindowRateLimiterOptions()
                    {
                        PermitLimit = emailLimiterOptions.PermitLimit,
                        Window = TimeSpan.FromMinutes(emailLimiterOptions.Window)
                    }));
        });
        
        return services;
    }
}