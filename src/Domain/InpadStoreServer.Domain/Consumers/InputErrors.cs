using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain;

public static class InputErrors
{
    public static Error NotFound(Guid sectionId) =>
        Error.NotFound("Inputs.NotFound", $"The input for section with id={sectionId} was not found");
}