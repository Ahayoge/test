using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.ForgotPassword;

internal sealed class ForgotPasswordCommandHandler(
    UserManager<User> userManager,
    IEmailManager emailManager) : ICommandHandler<ForgotPasswordCommand>
{
    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Model.Email).ConfigureAwait(false);

        if (user is null)
            return UserErrors.NotFoundByEmail(request.Model.Email);
        
        var token = await userManager.GeneratePasswordResetTokenAsync(user).ConfigureAwait(false);
        await emailManager.QueueResetPasswordMessage(user, token).ConfigureAwait(false);
        return Result.Success();
    }
}