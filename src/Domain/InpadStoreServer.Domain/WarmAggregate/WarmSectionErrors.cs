using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain.WarmAggregate;

public static class WarmSectionErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("WarmSection.NotFound", $"The warm section with id={id} was not found.");
}