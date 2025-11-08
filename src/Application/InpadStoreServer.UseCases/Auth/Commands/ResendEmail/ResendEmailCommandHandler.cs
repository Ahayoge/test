using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.ResendEmail;

internal sealed class ResendEmailCommandHandler(
    UserManager<User> userManager,
    IEmailManager emailManager)
    : ICommandHandler<ResendEmailCommand>
{
    public async Task<Result> Handle(ResendEmailCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Email).ConfigureAwait(false) is not { } user)
            return UserErrors.NotFoundByEmail(request.Email);

        if (user.EmailConfirmed)
            return UserErrors.EmailAlreadyConfirmed();
        
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user).ConfigureAwait(false);
        await emailManager.QueueEmailVerificationMessage(user, token).ConfigureAwait(false);
        return Result.Success();
    }
}