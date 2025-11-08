using System.Reflection;
using Asp.Versioning.ApiExplorer;
using InpadStoreServer.Api.Configuration.SwaggerSchemas;
using InpadStoreServer.Services.Settings;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace InpadStoreServer.Api.Configuration;

/// <summary>
/// Swagger configuration
/// </summary>
public static class SwaggerConfiguration
{
    private const string AppTitle = "Inpad Store Server API";

    /// <summary>
    /// Add OpenAPI to API
    /// </summary>
    /// <param name="services">Services collection</param>
    /// <param name="mainSettings"></param>
    /// <param name="swaggerSettings"></param>
    /// <param name="identitySettings"></param>
    public static IServiceCollection AddAppSwagger(this IServiceCollection services, 
        MainSettings mainSettings, 
        SwaggerSettings swaggerSettings,
        IdentitySettings identitySettings)
    {
        if (!swaggerSettings.Enabled)
            return services;

        services
            .AddOptions<SwaggerGenOptions>()
            .Configure<IApiVersionDescriptionProvider>((options, provider) =>
            {
                foreach (var avd in provider.ApiVersionDescriptions)
                    options.SwaggerDoc(avd.GroupName, new OpenApiInfo
                    {
                        Version = avd.GroupName,
                        Title = $"{AppTitle}"
                    });
            });

        services.AddSwaggerGen(options =>
        {
            options.SupportNonNullableReferenceTypes();
            options.SchemaFilter<SwaggerRequiredSchemaFilter>();

            options.UseInlineDefinitionsForEnums();

            options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());

            options.DescribeAllParametersInCamelCase();

            var xmlPath = Path.Combine(AppContext.BaseDirectory, "api.xml");
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter a valid token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new List<string>()
                }
            });
        });

        services.AddSwaggerExamplesFromAssemblies(Assembly.GetEntryAssembly());

        services.AddSwaggerGenNewtonsoftSupport();

        return services;
    }
}