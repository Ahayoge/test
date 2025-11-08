using RabbitMQ.Client;

namespace InpadStoreServer.Worker.MessageBroker.Consumers;

public interface IMessageBrokerConsumer
{
    Task BeginConsuming(IChannel channel);
}