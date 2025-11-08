using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain;

public static class SubjectErrors
{
    public static Error NotFound(Guid subjectId) =>
        Error.NotFound("Subjects.NotFound", $"The subject with id={subjectId} was not found");
    
    public static Error NotFoundReport(Guid subjectId) =>
        Error.NotFound("Subjects.NotFoundReport", $"The report for subject with id={subjectId} was not found");
}