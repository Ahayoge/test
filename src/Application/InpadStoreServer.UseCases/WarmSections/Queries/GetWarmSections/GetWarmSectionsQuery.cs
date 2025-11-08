using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.UseCases.WarmSections.Queries.GetWarmSections;

public sealed record GetWarmSectionsQuery(Guid WarmSubjectId) : IQuery<IEnumerable<WarmSectionInfoModel>>;