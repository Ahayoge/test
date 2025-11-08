using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.CreateCustomConsumer;

public record CreateCustomConsumerCommand(CustomConsumerModel Model) : ICommand;