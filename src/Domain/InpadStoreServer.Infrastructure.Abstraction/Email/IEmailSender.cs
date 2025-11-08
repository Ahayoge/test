using InpadStoreServer.Domain.Email;

namespace InpadStoreServer.Infrastructure.Abstraction.Email;

public interface IEmailSender
{
    Task SendAsync(EmailModel email);
}