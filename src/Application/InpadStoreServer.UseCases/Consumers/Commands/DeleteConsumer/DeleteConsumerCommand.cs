using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.Consumers.Commands.DeleteConsumer;

public sealed record DeleteConsumerCommand(Guid ConsumerId) : ICommand;