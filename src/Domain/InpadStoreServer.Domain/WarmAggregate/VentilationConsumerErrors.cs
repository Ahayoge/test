using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain.WarmAggregate;

public static class VentilationConsumerErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("VentilationConsumer.NotFound", $"The VentilationConsumer with id={id} was not found.");
}