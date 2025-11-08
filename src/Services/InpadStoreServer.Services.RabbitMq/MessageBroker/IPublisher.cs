using InpadStoreServer.Domain.Email;

namespace InpadStoreServer.Services.RabbitMq.MessageBroker;


public interface IPublisher
{
    Task QueueEmail(EmailModel email);
}
