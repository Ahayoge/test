using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using Polly;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace InpadStoreServer.Common.MessageBroker;

public class MessageBrokerConnectionManager(IConnectionFactory connectionFactory, ILogger<MessageBrokerConnectionManager> logger) : IMessageBrokerConnectionManager
{
    private readonly ILogger _logger = logger;
    private IConnection? _connection;
    private IChannel? _channel;
    
    public IChannel Channel => _channel ?? throw new InvalidOperationException("Message broker channel was not created yet.");
    
    public async Task TryCreateConnection()
    {
        _logger.LogWarning($"{connectionFactory.Uri}, {connectionFactory.UserName}, {connectionFactory.Password}");
        _connection ??= await CreateWithRetries(() => connectionFactory.CreateConnectionAsync()).ConfigureAwait(false);
    }

    public async Task TryCreateChannel()
    {
        if (_connection is null)
            throw new InvalidOperationException("No RabbitMq connection. A connection must be created first.");
        _channel ??= await CreateWithRetries(() => _connection.CreateChannelAsync());
    }
    
    private Task<T> CreateWithRetries<T>(Func<Task<T>> action)
    {
        return Policy.Handle<BrokerUnreachableException>().Or<SocketException>()
            .WaitAndRetryAsync(10, _ => TimeSpan.FromSeconds(5), (e, time) => _logger.LogWarning(e, "Failed to create. TimeSpan: {TimeSpan}.", time))
            .ExecuteAsync(action);
    }
    
    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.CloseAsync().ConfigureAwait(false);
            await _connection.DisposeAsync().ConfigureAwait(false);
        }

        if (_channel is not null)
        {
            await _channel.CloseAsync().ConfigureAwait(false);
            await _channel.DisposeAsync().ConfigureAwait(false);
        }
    }
}