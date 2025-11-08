using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain;

public static class SectionErrors
{
    public static Error NotFound(Guid sectionId) =>
        Error.NotFound("Sections.NotFound", $"The section with id={sectionId} was not found");
}