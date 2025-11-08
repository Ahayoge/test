using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.UseCases.WarmRegions.Queries.GetWarmState;

public sealed record GetWarmStateQuery(WarmStateQueryModel Query) : IQuery<PagedList<string>>;