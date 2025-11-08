using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain;

public static class ConsumerErrors
{
    public static Error NotFound(Guid consumerId) =>
        Error.NotFound("Consumer.NotFound", $"The consumer with id={consumerId} was not found");
}