using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.UpdateConsumer;

public sealed record UpdateConsumerCommand(UpdateConsumerModel Model) : ICommand<ConsumerModel>;