using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.Application.Services;

public class LicenseService(
    IIdentityService identityService,
    IUnitOfWork unitOfWork,
    UserManager<User> userManager) : ILicenseService
{
    public Task<bool> HasValidLicense()
    {
        var userId = identityService.GetUserIdentity();
        return HasValidLicense(userId);
    }

    public async Task<bool> HasValidLicense(Guid userId)
    {
        if (await userManager.FindByIdAsync(userId.ToString()) is not { } user)
            return false;

        if (await userManager.IsInRoleAsync(user, nameof(UserRole.Admin)))
            return true;
        
        var license = await unitOfWork.LicenseRepository.FindBy(l => l.UserId == userId);
        return license is not null && license.IsValid();
    }

    public async Task<bool> HasLimitedAccess()
    {
        var userId = identityService.GetUserIdentity();
        if (await userManager.FindByIdAsync(userId.ToString()) is not { } user)
            return true;
        
        if (await userManager.IsInRoleAsync(user, nameof(UserRole.Admin)))
            return false;
        
        var license = await unitOfWork.LicenseRepository.FindBy(l => l.UserId == userId);
        return license is not null && license.HasLimitedAccess();
    }
}