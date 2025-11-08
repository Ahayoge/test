using System.Security.Claims;
using InpadStoreServer.Infrastructure.Abstraction.Services;

namespace InpadStoreServer.Api.Services;

/// <summary>
/// Identity service
/// </summary>
public class IdentityService(IHttpContextAccessor contextAccessor) : IIdentityService
{
    /// <summary>
    /// Returns the GUID of the authorized user
    /// </summary>
    /// <returns></returns>
    public Guid GetUserIdentity()
    {
        if (contextAccessor.HttpContext is null)
            throw new InvalidOperationException("HttpContext is null");
        return Guid.Parse(contextAccessor.HttpContext.User.Claims.First(x => x.Type.Equals(ClaimTypes.NameIdentifier)).Value);
    }
}