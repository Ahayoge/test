using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Account.Commands.UpdateUserInfo;

internal sealed class UpdateUserInfoCommandHandler(
    UserManager<User> userManager,
    IIdentityService identityService) : ICommandHandler<UpdateUserInfoCommand>
{
    public async Task<Result> Handle(UpdateUserInfoCommand request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();
        if (await userManager.FindByIdAsync(userId.ToString()).ConfigureAwait(false) is not { } user)
            return UserErrors.NotFound(userId);
        
        user.Update(request.Model.Email, request.Model.Name, request.Model.Surname);
        var result = await userManager.UpdateAsync(user).ConfigureAwait(false);
        if (result.Succeeded is false)
        {
            return UserErrors.UpdateError(result.Errors);
        }
        return Result.Success();
    }
}