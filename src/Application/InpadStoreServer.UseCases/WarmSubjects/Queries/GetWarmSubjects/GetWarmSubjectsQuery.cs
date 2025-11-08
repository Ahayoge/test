using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.UseCases.WarmSubjects.Queries.GetWarmSubjects;

public sealed record GetWarmSubjectsQuery : IQuery<List<WarmSubjectModel>>;