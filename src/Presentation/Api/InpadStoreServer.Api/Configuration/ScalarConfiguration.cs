using Scalar.AspNetCore;

namespace InpadStoreServer.Api.Configuration;

/// <summary>
/// Scalar configuration
/// </summary>
public static class ScalarConfiguration
{
    /// <summary>
    /// Use scalar open api
    /// </summary>
    /// <param name="app">Web application</param>
    public static void UseAppScalar(this WebApplication app)
    {
        app.UseSwagger(options => { options.RouteTemplate = "/docs/{documentName}/api.yaml"; });
        
        app.MapScalarApiReference(opt =>
        {
            opt.WithOpenApiRoutePattern("/docs/{documentName}/api.yaml");
            opt.Title = "Inpad Store Server Api";
            opt.Theme = ScalarTheme.BluePlanet;
            opt.DefaultHttpClient = new(ScalarTarget.Http, ScalarClient.Http11);
        });
    }
}