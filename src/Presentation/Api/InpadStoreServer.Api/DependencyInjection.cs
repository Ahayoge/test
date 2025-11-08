using InpadStoreServer.Api.Authentication;
using InpadStoreServer.Api.Configuration;
using InpadStoreServer.Api.Services;
using InpadStoreServer.Application;
using InpadStoreServer.Infrastructure.Abstraction.Providers;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.Services.Cache;
using InpadStoreServer.Services.EmailSender;
using InpadStoreServer.Services.FileStorage;
using InpadStoreServer.Services.Logger;
using InpadStoreServer.Services.RabbitMq;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.UseCases;

namespace InpadStoreServer.Api;

/// <summary>
/// Register all application services
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Extension for DI <see cref="IServiceCollection"/>
    /// </summary>
    /// <param name="services">IServiceCollection</param>
    /// <param name="configuration">IConfiguration</param>
    /// <returns></returns>
    public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration? configuration = null)
    {
        services
            .AddMainSettings()
            .AddSwaggerSettings()
            .AddLogSettings()
            .AddIdentitySettings()
            .AddEmailSettings()
            .AddFileStorageSettings()
            .AddWebSettings()
            .AddCacheSettings()
            .AddRabbitMqSettings()
            .AddJwtSettings()
            .AddMessageBrokers()
            .AddAppHealthChecks()
            .AddAppVersioning()
            .AddAppAutoMappers()
            .AddAppLogger()
            .AddAppFileStorage()
            .AddEmailSender()
            .AddCacheService()
            .AddApplication()
            .AddUseCases()
            .AddDomainServices()
            ;

        services.AddTransient<IIdentityService, IdentityService>();
        services.AddTransient<IJwtProvider, JwtProvider>();
        return services;
    }
}