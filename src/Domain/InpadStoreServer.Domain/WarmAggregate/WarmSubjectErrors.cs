using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain.WarmAggregate;

public static class WarmSubjectErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("WarmSubject.NotFound", $"The Warm subject with id={id} was not found.");
}