using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.DeleteHotWaterSupplyConsumer;

public sealed record DeleteHotWaterSupplyConsumerCommand(Guid Id) : ICommand;