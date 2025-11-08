using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.UseCases.WarmSubjects.Queries.GetWarmSubject;

public sealed record GetWarmSubjectByIdQuery(Guid Id) : IQuery<WarmSubjectModel>;