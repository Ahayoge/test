using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Queries.GetSubjects;

public sealed record GetSubjectsQuery : IQuery<IEnumerable<SubjectModel>>;