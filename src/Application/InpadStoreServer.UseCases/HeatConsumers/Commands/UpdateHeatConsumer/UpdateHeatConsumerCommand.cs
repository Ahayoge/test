using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.HeatConsumers.Models;

namespace InpadStoreServer.UseCases.HeatConsumers.Commands.UpdateHeatConsumer;

public sealed record UpdateHeatConsumerCommand(UpdateHeatConsumerModel Model) : ICommand<HeatConsumerModel>;