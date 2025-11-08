using InpadStoreServer.Infrastructure.Abstraction.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InpadStoreServer.Api.Attributes;

/// <summary>
/// License attribute
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class LicenseAttribute : Attribute, IAsyncActionFilter
{
    /// <summary>
    /// Invoke middleware and handle license
    /// </summary>
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var licenseService = context.HttpContext.RequestServices.GetRequiredService<ILicenseService>();
        if (await licenseService.HasValidLicense().ConfigureAwait(false) is false)
        {
            context.Result = new JsonResult(new { error = "License is invalid" })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }
        
        await next();
    }
}