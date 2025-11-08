using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.AddConsumer;

public sealed record AddConsumerCommand(CreateConsumerModel Model) : ICommand<ConsumerModel>;