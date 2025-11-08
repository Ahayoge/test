using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Queries.GetKnownConsumers;

public sealed record GetKnownConsumersQuery(Guid SubjectId, QueryModel Query) : IQuery<PagedList<KnownConsumerModel>>;