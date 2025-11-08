using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain.WarmAggregate;

public static class HeatConsumerErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("HeatConsumer.NotFound", $"The HeatConsumer with id={id} was not found");
}