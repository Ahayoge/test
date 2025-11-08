using System.Text.Json;
using InpadStoreServer.Common.Exceptions;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.Common.Responses;

namespace InpadStoreServer.Api.Middlewares;

/// <summary>
/// Exception handling middleware
/// </summary>
public class ExceptionsMiddleware(RequestDelegate next, ILogger<ExceptionsMiddleware> logger)
{
    /// <summary>
    /// Invoke middleware and handle any exceptions
    /// </summary>
    /// <param name="context"></param>
    public async Task InvokeAsync(HttpContext context)
    { 
        ErrorResponse? response = null;
        try
        {
            await next.Invoke(context);
        }
        catch (ProcessException e)
        {
            logger.LogError(e, "Unhandled Process exception");
            response = e.ToErrorResponse();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unhandled exception");
            response = e.ToErrorResponse();
        }
        finally
        {
            if (response is not null)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(response)).ConfigureAwait(false);
                await context.Response.StartAsync().ConfigureAwait(false);
                await context.Response.CompleteAsync().ConfigureAwait(false);
                logger.LogError("Result with errors: {@ErrorResponse}", response);
            }
        }
    }
}