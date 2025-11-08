using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Queries.GetConsumerById;

public record GetConsumerByIdQuery(Guid ConsumerId) : IQuery<ConsumerModel>;