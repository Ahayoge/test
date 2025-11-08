using RabbitMQ.Client;

namespace InpadStoreServer.Worker.MessageBroker;

public static class IModelExtensions
{
    public static async Task<string> SetupQueue(this IChannel channel, string exchange, string routingKey)
    {
        var queue = exchange + '.' + routingKey;
        await channel.QueueDeclareAsync(queue, durable: false, exclusive: false, autoDelete: false);
        await channel.QueueBindAsync(queue, exchange, routingKey);
        return queue;
    }
}