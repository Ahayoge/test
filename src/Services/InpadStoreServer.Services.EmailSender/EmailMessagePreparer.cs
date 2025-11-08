using InpadStoreServer.Common.Extensions;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Email;
using InpadStoreServer.Domain.Email.Constants;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.Services.Settings;
using MimeKit;
using MimeKit.Text;

namespace InpadStoreServer.Services.EmailSender;

public class EmailMessagePreparer(
    WebSettings webSettings, 
    EmailSettings emailSettings) : IEmailMessagePreparer
{
    private const string Email = "Email";
    private const string Token = "Token";
    
    public EmailModel GetVerificationEmail(User user, string token)
    {
        var confirmationLink = new Uri($"{webSettings.Url}/verify-email")
            .AddParameter(Email, user.Email ?? string.Empty)
            .AddParameter(Token, token);

        return new EmailModel(
            EmailSubject.Verification,
            EmailBody.Verification(user.Name ?? string.Empty, confirmationLink.ToString()),
            user.Email ?? string.Empty
        );
    }

    public EmailModel GetResetPasswordEmail(User user, string token)
    {
        var uri = new Uri($"{webSettings.Url}/reset-password")
            .AddParameter(Email, user.Email ?? string.Empty)
            .AddParameter(Token, token);
        
        return new EmailModel(
            EmailSubject.PasswordReset,
            EmailBody.PasswordReset(user.Name ?? string.Empty, uri.ToString()),
            user.Email ?? string.Empty);
    }

    public EmailModel GetSuccessRegistrationEmail(User user)
    {
        var uri = new Uri($"{webSettings.Url}");
        return new EmailModel(
            EmailSubject.SuccessRegistration,
            EmailBody.SuccessRegistration(user.Name ?? string.Empty, uri.ToString()), 
            user.Email ?? string.Empty);
    }

    public EmailModel GetLicenseProvisionEmail(User user)
    {
        var uri = new Uri($"{webSettings.Url}");
        var licenseName = GetLicenseName(user);
        return new EmailModel(
            EmailSubject.LicenseProvision,
            EmailBody.LicenseProvision(user.Name ?? string.Empty, uri.ToString(), licenseName),
            user.Email ?? string.Empty);

    }

    public EmailModel GetRemoveLicenseProvisionEmail(User user, License license)
    {
        var licenseName = MapLicenseTypeToName(license.LicenseType);
        return new EmailModel(
            EmailSubject.RemoveLicenseProvision,
            EmailBody.LicenseDeactivate(user.Name ?? string.Empty, licenseName),
            user.Email ?? string.Empty);
    }

    public EmailModel GetLeadsMessage(LeadsModel model)
    {
        const string inpadStoreEmail = "info@inpad.store";
        
        return new EmailModel(
            EmailSubject.Leads,
            EmailBody.LeadsMessage(model),
            inpadStoreEmail);
    }

    private string GetLicenseName(User user)
    {
        if (user.License is null)
            return "Неизвестно";

        return MapLicenseTypeToName(user.License.LicenseType);
    }

    private string MapLicenseTypeToName(LicenseType licenseType) => licenseType switch
    {
        LicenseType.Trial7 => "Триал - 7 дней",
        LicenseType.Trial14 => "Триал - 14 дней",
        LicenseType.Month1 => "Полная версия - 30 дней",
        LicenseType.Month3 => "Полная версия - 3 месяца",
        LicenseType.Month6 => "Полная версия - 6 месяцев",
        LicenseType.Month12 => "Полная версия - 12 месяцев",
        _ => throw new ArgumentOutOfRangeException()
    };

    public MimeMessage ToMimeMessage(EmailModel email)
    {
        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress(email.Subject, emailSettings.From));
        emailMessage.To.Add(new MailboxAddress("", email.DestinationEmail));
        emailMessage.Subject = email.Subject;
        emailMessage.Body = new TextPart(TextFormat.Html)
        {
            Text = email.Body
        };
        
        return emailMessage;
    }
}