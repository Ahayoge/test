using InpadStoreServer.Common.MessageBroker;
using InpadStoreServer.Services.RabbitMq.MessageBroker;
using InpadStoreServer.Services.Settings;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace InpadStoreServer.Services.RabbitMq;

public static class DependencyInjection
{
    public static IServiceCollection AddMessageBrokers(this IServiceCollection services)
    {
        var rabbitMqSettings = Common.Settings.Settings.Load<RabbitMqSettings>(RabbitMqSettings.SectionName);
        services.AddHostedService<MessageBrokerStartup>();
        services.AddSingleton<IMessageBrokerConnectionManager, MessageBrokerConnectionManager>();
        services.AddTransient<IPublisher>(s =>
            new Publisher(s.GetRequiredService<IMessageBrokerConnectionManager>().Channel));
        services.AddTransient<IConnectionFactory>(_ => new ConnectionFactory
        {
            Uri = new Uri(rabbitMqSettings.Uri),
            UserName = rabbitMqSettings.UserName,
            Password = rabbitMqSettings.Password,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(20),
        });

        return services;
    }
}
