using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain.WarmAggregate;

public static class WarmRegionErrors
{
    public static Error AlreadyExist(string name) =>
        Error.Conflict("WarmRegion.SameRegion", $"The Warm region with name={name} is already exist");
    
    public static Error NotFound(string state) =>
        Error.NotFound("WarmRegions.NotFound", $"Warm region with state={state} was not found");
    
    public static Error NotFoundByName(string name) =>
        Error.NotFound("WarmRegions.NotFoundByName", $"Warm region with name={name} was not found");
}