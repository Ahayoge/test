using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Email;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.Services.RabbitMq.MessageBroker;
using Microsoft.Extensions.Logging;

namespace InpadStoreServer.Services.EmailSender;

public class EmailManager(
    IEmailMessagePreparer emailMessagePreparer,
    IPublisher publisher,
    ILogger<EmailManager> logger) : IEmailManager
{
    public Task QueueEmailVerificationMessage(User user, string token)
    {
        var email = emailMessagePreparer.GetVerificationEmail(user, token);
        return QueueEmail(email);
    }

    public Task QueueResetPasswordMessage(User user, string token)
    {
        var email = emailMessagePreparer.GetResetPasswordEmail(user, token);
        return QueueEmail(email);
    }

    public Task QueueSuccessRegistrationMessage(User user)
    {
        var email = emailMessagePreparer.GetSuccessRegistrationEmail(user);
        return QueueEmail(email);
    }

    public Task QueueLicenseProvisioningMessage(User user)
    {
        var email = emailMessagePreparer.GetLicenseProvisionEmail(user);
        return QueueEmail(email);
    }

    public Task QueueRemoveLicenseProvisioningMessage(User user, License license)
    {
        var email = emailMessagePreparer.GetRemoveLicenseProvisionEmail(user, license);
        return QueueEmail(email);
    }

    public Task QueueLeadsMessage(LeadsModel model)
    {
        var email = emailMessagePreparer.GetLeadsMessage(model);
        return QueueEmail(email);
    }

    private Task QueueEmail(EmailModel message)
    {
        logger.LogInformation("The message {@email} was sent to the queue", message);
        publisher.QueueEmail(message);
        return Task.CompletedTask;
    }
}