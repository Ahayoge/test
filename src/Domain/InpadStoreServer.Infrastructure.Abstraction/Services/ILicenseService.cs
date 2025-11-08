namespace InpadStoreServer.Infrastructure.Abstraction.Services;

public interface ILicenseService
{
    Task<bool> HasValidLicense(Guid userId);
    Task<bool> HasValidLicense();
    Task<bool> HasLimitedAccess();
}