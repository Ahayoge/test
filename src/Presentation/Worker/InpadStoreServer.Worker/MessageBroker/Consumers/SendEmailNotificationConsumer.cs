using InpadStoreServer.Common.MessageBroker;
using InpadStoreServer.Domain.Email;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using RabbitMQ.Client.Events;

namespace InpadStoreServer.Worker.MessageBroker.Consumers;

public class SendEmailNotificationConsumer(IEmailSender emailSender, ILogger<SendEmailNotificationConsumer> logger) : MessageBrokerConsumer<EmailModel>
{
    protected override string Exchange => MessageBrokerConstants.Exchanges.InpadStore;
    
    protected override string RoutingKey => MessageBrokerConstants.RoutingKeys.SendEmail;

    protected override ILogger GetLogger() => logger;

    protected override async Task HandleDelivery(EmailModel email, BasicDeliverEventArgs args)
    {
        logger.LogInformation($"RABBITMQ::: {MessageBrokerConstants.RoutingKeys.SendEmail}:");
        await emailSender.SendAsync(email).ConfigureAwait(false);
        if (Channel is not null) 
            await Channel.BasicAckAsync(args.DeliveryTag, multiple: false);
    }
}