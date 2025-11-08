using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.VentilationConsumers.Commands.DeleteVentilationConsumer;

public sealed record DeleteVentilationConsumerCommand(Guid Id) : ICommand;