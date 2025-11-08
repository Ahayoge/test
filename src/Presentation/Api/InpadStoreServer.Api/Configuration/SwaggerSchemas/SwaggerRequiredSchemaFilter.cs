using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace InpadStoreServer.Api.Configuration.SwaggerSchemas;

/// <summary>
/// Swagger required schema filter
/// </summary>
public sealed class SwaggerRequiredSchemaFilter : ISchemaFilter
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="schema"></param>
    /// <param name="context"></param>
    /// <exception cref="MissingFieldException"></exception>
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema.Properties == null)
            return;

        foreach (var prop in schema.Properties)
        {
            if (prop.Value.Nullable)
                continue;

            schema.Required.Add(prop.Key);
        }
    }
}