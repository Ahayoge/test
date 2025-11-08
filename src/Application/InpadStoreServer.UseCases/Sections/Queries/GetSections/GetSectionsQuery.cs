using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Queries.GetSections;

public sealed record GetSectionsQuery(Guid SubjectId) : IQuery<IEnumerable<SectionModel>>;