using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.VerifyEmail;

internal sealed class VerifyEmailCommandHandler(
    UserManager<User> userManager,
    IEmailManager emailManager) : ICommandHandler<VerifyEmailCommand>
{
    public async Task<Result> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Model.Email).ConfigureAwait(false) is not { } user)
            return UserErrors.NotFoundByEmail(request.Model.Email);

        var result = await userManager.ConfirmEmailAsync(user, request.Model.Token).ConfigureAwait(false);
        if (result.Succeeded is false)
            return UserErrors.VerifyEmail(result.Errors);
        
        user.CreateOrUpdateLicense(LicenseType.Trial7);
        result = await userManager.UpdateAsync(user).ConfigureAwait(false);
        if (result.Succeeded is false)
            return UserErrors.UpdateError(result.Errors);

        await emailManager.QueueSuccessRegistrationMessage(user);
        return Result.Success();
    }
}