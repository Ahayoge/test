using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Queries.GetRegions;

public sealed record GetRegionsQuery(RegionQueryModel Query) : IQuery<PagedList<RegionModel>>;