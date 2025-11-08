using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Licenses.Commands.CancelUserLicense;

internal sealed class RemoveUserLicenseCommandHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    IEmailManager emailManager) : ICommandHandler<RemoveUserLicenseCommand>
{
    public async Task<Result> Handle(RemoveUserLicenseCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Email) is not { } user)
            return UserErrors.NotFoundByEmail(request.Email);

        var license = user.License;
        
        if (license is null)
            return Result.Success(); // ignore deleting if user doesnt have license
        
        await unitOfWork.LicenseRepository.DeleteByIdAsync(license.Uid, cancellationToken);
        user.RemoveLicense();
        var result = await userManager.UpdateAsync(user).ConfigureAwait(false);
        if (result.Succeeded is false)
            return UserErrors.UpdateError(result.Errors);

        await emailManager.QueueRemoveLicenseProvisioningMessage(user, license);
        return Result.Success();
    }
}