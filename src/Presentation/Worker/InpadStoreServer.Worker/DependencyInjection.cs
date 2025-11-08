using InpadStoreServer.Common.MessageBroker;
using InpadStoreServer.Common.Settings;
using InpadStoreServer.Services.EmailSender;
using InpadStoreServer.Services.Logger;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.Worker.MessageBroker;
using InpadStoreServer.Worker.MessageBroker.Consumers;
using RabbitMQ.Client;

namespace InpadStoreServer.Worker;

public static class DependencyInjection
{
    public static IServiceCollection RegisterAppServices(this IServiceCollection services)
    {
        services
            .AddAppLogger()
            .AddEmailSender()
            .AddEmailSettings()
            .AddMainSettings()
            .AddRabbitMqSettings()
            .AddWebSettings()
            .AddMessageBrokers()
            ;

        return services;
    }

    public static IServiceCollection AddMessageBrokers(this IServiceCollection services)
    {
        var rabbitMqSettings = Settings.Load<RabbitMqSettings>(RabbitMqSettings.SectionName);
        
        services.AddHostedService<ConsumersManager>()
            .AddTransient<IConnectionFactory>(_ => new ConnectionFactory
            {
                Uri = new Uri(rabbitMqSettings.Uri),
                RequestedConnectionTimeout = TimeSpan.FromSeconds(20)
            })
            .AddSingleton<IMessageBrokerConnectionManager, MessageBrokerConnectionManager>()
            .AddTransient<IMessageBrokerConsumer, SendEmailNotificationConsumer>();
        
        return services;
    }
}