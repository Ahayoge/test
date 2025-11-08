using InpadStoreServer.Common.Exceptions;
using InpadStoreServer.Domain.Email;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.Services.Settings;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;

namespace InpadStoreServer.Services.EmailSender;

public class EmailSender(
    ILogger<EmailSender> logger,
    IEmailMessagePreparer preparer,
    EmailSettings emailSettings) : IEmailSender
{
    public async Task SendAsync(EmailModel email)
    {
        var message = preparer.ToMimeMessage(email);
        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(emailSettings.SmtpServer, emailSettings.Port, emailSettings.EnableSsl).ConfigureAwait(false);
            await client.AuthenticateAsync(emailSettings.UserName, emailSettings.Password).ConfigureAwait(false);
            await client.SendAsync(message).ConfigureAwait(false);
            logger.LogInformation("Email to {EmailMessage}", message);
        }
        catch (Exception e)
        {
            logger.LogError(e.Message, "Failed to send email via SMTP");
            throw new ProcessException(e);
        }
        finally
        {
            await client.DisconnectAsync(true).ConfigureAwait(false);
        }
    }
}