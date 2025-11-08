using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.CopyConsumer;

public record CopyConsumerCommand(CopyConsumerModel CopyConsumerModel) : ICommand<ConsumerModel>;