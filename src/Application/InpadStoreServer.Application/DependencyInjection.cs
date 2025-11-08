using System.Reflection;
using InpadStoreServer.Application.Behaviors;
using InpadStoreServer.Application.Services;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(
            cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingPipelineBehavior<,>));

        return services;
    }

    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddTransient<ILicenseService, LicenseService>();

        return services;
    }
}