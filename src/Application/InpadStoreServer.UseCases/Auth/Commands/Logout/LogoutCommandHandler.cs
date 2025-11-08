using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.Logout;

internal sealed class LogoutCommandHandler(UserManager<User> userManager) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByIdAsync(request.UserId).ConfigureAwait(false) is not { } user)
            return UserErrors.NotFound(Guid.Parse(request.UserId));
        
        user.ResetRefreshToken();
        await userManager.UpdateAsync(user).ConfigureAwait(false);
        return Result.Success();
    }
}