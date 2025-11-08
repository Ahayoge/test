using InpadStoreServer.Domain.Common.Result;

namespace InpadStoreServer.Domain;

public class KnowConsumerErrors
{
    public static Error AlreadyExists(string name) =>
        Error.Conflict("KnowConsumer.AlreadyExists", $"The know-consumer with name={name} already exists");
}