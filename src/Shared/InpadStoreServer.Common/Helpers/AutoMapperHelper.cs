using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Common.Helpers;

public static class AutoMappersRegisterHelper
{
    public static void Register(IServiceCollection services)
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(s => s.FullName != null && s.FullName.ToLower().StartsWith("inpadstoreserver."));

        services.AddAutoMapper(assemblies);
    }
}