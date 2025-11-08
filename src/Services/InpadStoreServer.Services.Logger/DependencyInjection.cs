using InpadStoreServer.Services.Logger.Logger;
using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Services.Logger;

public static class DependencyInjection
{
    public static IServiceCollection AddAppLogger(this IServiceCollection services)
    {
        return services
            .AddSingleton<IAppLogger, AppLogger>();
    }
}