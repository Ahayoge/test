using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Email;

namespace InpadStoreServer.Infrastructure.Abstraction.Email;

public interface IEmailManager
{
    Task QueueEmailVerificationMessage(User user, string token);
    Task QueueResetPasswordMessage(User user, string token);
    Task QueueSuccessRegistrationMessage(User user);
    Task QueueLicenseProvisioningMessage(User user);
    Task QueueRemoveLicenseProvisioningMessage(User user, License license);
    Task QueueLeadsMessage(LeadsModel model);
}