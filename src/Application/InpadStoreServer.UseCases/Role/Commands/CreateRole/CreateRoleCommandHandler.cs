using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Role.Commands.CreateRole;

internal sealed class CreateRoleCommandHandler(RoleManager<UserRole> roleManager) : ICommandHandler<CreateRoleCommand>
{
    public async Task<Result> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (await roleManager.RoleExistsAsync(request.Model.RoleName))
            return RolesErrors.AlreadyExist(request.Model.RoleName);
        
        var result = await roleManager.CreateAsync(new UserRole(request.Model.RoleName));

        if (result.Succeeded is false)
            return RolesErrors.CreateError(result.Errors.ToList());
        
        return Result.Success();
    }
}