using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.HeatConsumers.Models;

namespace InpadStoreServer.UseCases.HeatConsumers.Commands.AddHeatConsumer;

public sealed record AddHeatConsumerCommand(AddHeatConsumerModel Model) : ICommand<HeatConsumerModel>;