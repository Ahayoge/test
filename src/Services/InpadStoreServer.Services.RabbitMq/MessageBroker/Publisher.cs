using System.Text;
using System.Text.Json;
using InpadStoreServer.Common.MessageBroker;
using InpadStoreServer.Domain.Email;
using RabbitMQ.Client;

namespace InpadStoreServer.Services.RabbitMq.MessageBroker;

public class Publisher(IChannel channel) : IPublisher
{
    public Task QueueEmail(EmailModel email) =>
        BasicPublish(MessageBrokerConstants.Exchanges.InpadStore, MessageBrokerConstants.RoutingKeys.SendEmail, email);
    
    private Task BasicPublish(string exchange, string routingKey, object body)
    {
        return channel.BasicPublishAsync(
            exchange: exchange,
            routingKey: routingKey,
            body: Encoding.UTF8.GetBytes(JsonSerializer.Serialize(body)))
            .AsTask();
    }
}
