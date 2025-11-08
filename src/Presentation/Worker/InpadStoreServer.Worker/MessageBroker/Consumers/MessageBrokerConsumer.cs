using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace InpadStoreServer.Worker.MessageBroker.Consumers;

public abstract class MessageBrokerConsumer<T> : IMessageBrokerConsumer
{
    private static readonly SemaphoreSlim ConcurrentDeliveriesSemaphore = new(10);
    private ILogger? _logger;
    private IChannel? _channel;

    protected ILogger Logger => _logger ??= GetLogger();

    protected abstract string Exchange { get; }

    protected abstract string RoutingKey { get; }

    protected IChannel? Channel => _channel;

    protected abstract ILogger GetLogger();
    
    public async Task BeginConsuming(IChannel channel)
    {
        if (_channel is not null)
            throw new InvalidOperationException("Consuming has already begun.");
        _channel = channel;

        var asyncConsumer = new AsyncEventingBasicConsumer(channel);

        asyncConsumer.ReceivedAsync += OnDeliveryReceived;

        await channel.BasicConsumeAsync(queue: await channel.SetupQueue(Exchange, RoutingKey), autoAck: false, consumer: asyncConsumer);
    }
    
    protected virtual async Task OnDeliveryReceived(object sender, BasicDeliverEventArgs args)
    {
        try
        {
            await ConcurrentDeliveriesSemaphore.WaitAsync().ConfigureAwait(false);

            var body = JsonSerializer.Deserialize<T>(args.Body.ToArray()) ?? throw new Exception("Failed to deserialize body or empty body received.");
            await HandleDelivery(body, args).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            if (_channel is not null) 
                await _channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);

            Logger.LogError(e, "Failed to deserialize delivery {Delivery}.", Encoding.Default.GetString(args.Body.ToArray()));
        }
        finally
        {
            ConcurrentDeliveriesSemaphore.Release();
        }
    }

    protected abstract Task HandleDelivery(T model, BasicDeliverEventArgs args);
}