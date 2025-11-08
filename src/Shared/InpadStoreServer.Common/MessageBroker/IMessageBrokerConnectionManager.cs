using RabbitMQ.Client;

namespace InpadStoreServer.Common.MessageBroker;

public interface IMessageBrokerConnectionManager : IAsyncDisposable
{
    IChannel Channel { get; }
    Task TryCreateConnection();
    Task TryCreateChannel();
}