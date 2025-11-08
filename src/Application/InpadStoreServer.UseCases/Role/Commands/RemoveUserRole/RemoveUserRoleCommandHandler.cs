using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Role.Commands.RemoveUserRole;

internal sealed class RemoveUserRoleCommandHandler(UserManager<User> userManager) : ICommandHandler<RemoveUserRoleCommand>
{
    public async Task<Result> Handle(RemoveUserRoleCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Model.Email) is not { } user)
            return UserErrors.NotFoundByEmail(request.Model.Email);

        var result = await userManager.RemoveFromRoleAsync(user, request.Model.Role.ToString());

        if (result.Succeeded is false)
            UserErrors.RemoveRoleError(result.Errors.ToList());
        
        return Result.Success();
    }
}