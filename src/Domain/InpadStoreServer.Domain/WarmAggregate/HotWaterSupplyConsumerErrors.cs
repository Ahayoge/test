using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain.WarmAggregate;

public static class HotWaterSupplyConsumerErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("HotWaterSupplyConsumer.NotFound", $"The HotWaterSupplyConsumer with id={id} was not found");
}