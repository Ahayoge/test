using InpadStoreServer.Common.MessageBroker;
using InpadStoreServer.Worker.MessageBroker.Consumers;

namespace InpadStoreServer.Worker.MessageBroker;

public class ConsumersManager(
    IMessageBrokerConnectionManager connectionManager, 
    IEnumerable<IMessageBrokerConsumer> consumers) : MessageBrokerStartup(connectionManager)
{
    protected override void SetupQueues()
    {
        base.SetupQueues();

        foreach (var consumer in consumers)
            consumer.BeginConsuming(ConnectionManager.Channel);
    }
}