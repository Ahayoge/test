using InpadStoreServer.Common.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Configuration;

/// <summary>
/// Extensions
/// </summary>
public static class ControllerAndViewsConfiguration
{
    /// <summary>
    /// Registration Controllers
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddAppControllerAndViews(this IServiceCollection services)
    {
        services
            .AddControllers()
            .AddNewtonsoftJson(options => options.SerializerSettings.SetDefaultSettings())
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                    new BadRequestObjectResult(context.ModelState.ToErrorResponse());
            });

        return services;
    }

    /// <summary>
    /// Adding middlewares for controllers
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static IEndpointRouteBuilder UseAppControllerAndViews(this IEndpointRouteBuilder app)
    {
        app.MapControllers();

        return app;
    }
}