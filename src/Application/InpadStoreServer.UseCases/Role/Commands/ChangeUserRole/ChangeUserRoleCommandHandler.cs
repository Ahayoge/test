using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Role.Commands.ChangeUserRole;

internal sealed class ChangeUserRoleCommandHandler(UserManager<User> userManager) : ICommandHandler<ChangeUserRoleCommand>
{
    public async Task<Result> Handle(ChangeUserRoleCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Model.Email) is not { } user)
            return UserErrors.NotFoundByEmail(request.Model.Email);
        
        var userRoles = await userManager.GetRolesAsync(user).ConfigureAwait(false);
        if (userRoles.Count > 0)
            await userManager.RemoveFromRolesAsync(user, userRoles).ConfigureAwait(false);
        
        var result = await userManager.AddToRoleAsync(user, request.Model.Role.ToString()).ConfigureAwait(false);
        if (result.Succeeded is false)
            UserErrors.AddRoleError(result.Errors.ToList());

        return Result.Success();
    }
}