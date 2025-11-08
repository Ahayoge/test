using InpadStoreServer.Infrastructure.Abstraction.FileStorage;
using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Services.FileStorage;

public static class DependencyInjection
{
    public static IServiceCollection AddAppFileStorage(this IServiceCollection services)
    {
        services.AddSingleton<IFileStorage, FileStorage>();
        
        return services;
    }
}