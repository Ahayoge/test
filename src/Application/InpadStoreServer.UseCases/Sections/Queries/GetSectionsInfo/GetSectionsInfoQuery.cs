using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Queries.GetSectionsInfo;

public record GetSectionsInfoQuery(Guid SubjectId) : IQuery<IEnumerable<SectionInfoModel>>;