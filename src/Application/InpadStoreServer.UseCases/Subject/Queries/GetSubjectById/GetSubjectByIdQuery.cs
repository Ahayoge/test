using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Queries.GetSubjectById;

public sealed record GetSubjectByIdQuery(Guid SubjectId) : IQuery<SubjectModel>;