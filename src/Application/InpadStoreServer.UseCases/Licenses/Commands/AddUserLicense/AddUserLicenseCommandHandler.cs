using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Licenses.Commands.AddUserLicense;

internal sealed class AddUserLicenseCommandHandler(
    UserManager<User> userManager,
    IEmailManager emailManager) : ICommandHandler<AddUserLicenseCommand>
{
    public async Task<Result> Handle(AddUserLicenseCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Model.Email) is not { } user)
            return UserErrors.NotFoundByEmail(request.Model.Email);

        user.CreateOrUpdateLicense(request.Model.LicenseType);
        var result = await userManager.UpdateAsync(user);
        if (result.Succeeded is false)
            return UserErrors.UpdateError(result.Errors);

        await emailManager.QueueLicenseProvisioningMessage(user);
        return Result.Success();
    }
}