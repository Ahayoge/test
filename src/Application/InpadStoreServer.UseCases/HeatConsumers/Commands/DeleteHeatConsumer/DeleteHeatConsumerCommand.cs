using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.HeatConsumers.Commands.DeleteHeatConsumer;

public sealed record DeleteHeatConsumerCommand(Guid Id) : ICommand;