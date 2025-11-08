using InpadStoreServer.Infrastructure.Abstraction.Caching;
using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Services.Cache;

public static  class DependencyInjection
{
    public static IServiceCollection AddCacheService(this IServiceCollection services)
    {
        services.AddSingleton<ICacheService, CacheService>();
        
        return services;
    }
}