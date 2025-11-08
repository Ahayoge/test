using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Queries.GetConsumerGroups;

public record GetConsumerGroupQuery(QueryModel Query) : IQuery<PagedList<ConsumerGroupModel>>;