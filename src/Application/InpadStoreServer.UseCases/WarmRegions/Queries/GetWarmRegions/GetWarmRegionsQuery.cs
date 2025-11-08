using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.UseCases.WarmRegions.Queries.GetWarmRegions;

public record GetWarmRegionsQuery(WarmRegionQueryModel Query) : IQuery<PagedList<WarmRegionModel>>;