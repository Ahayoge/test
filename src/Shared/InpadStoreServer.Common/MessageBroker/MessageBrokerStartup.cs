using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;

namespace InpadStoreServer.Common.MessageBroker;

public class MessageBrokerStartup(IMessageBrokerConnectionManager connectionManager) : IHostedService
{
    protected IMessageBrokerConnectionManager ConnectionManager => connectionManager;
    
    public virtual async Task StartAsync(CancellationToken cancellationToken)
    {
        await connectionManager.TryCreateConnection();
        await connectionManager.TryCreateChannel();
        await DeclareExchanges();
        SetupQueues();
    }

    private async Task DeclareExchanges()
    {
        await connectionManager.Channel.ExchangeDeclareAsync(MessageBrokerConstants.Exchanges.InpadStore, ExchangeType.Direct, durable: true, autoDelete: false);
    }

    protected virtual void SetupQueues()
    {
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}