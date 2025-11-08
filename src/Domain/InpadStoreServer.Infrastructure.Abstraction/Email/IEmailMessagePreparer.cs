using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Email;
using MimeKit;

namespace InpadStoreServer.Infrastructure.Abstraction.Email;

public interface IEmailMessagePreparer
{
    EmailModel GetVerificationEmail(User user, string token);
    EmailModel GetResetPasswordEmail(User user, string token);
    EmailModel GetSuccessRegistrationEmail(User user);
    EmailModel GetLicenseProvisionEmail(User user);
    EmailModel GetRemoveLicenseProvisionEmail(User user, License license);
    EmailModel GetLeadsMessage(LeadsModel model);
    MimeMessage ToMimeMessage(EmailModel emailModel);
}