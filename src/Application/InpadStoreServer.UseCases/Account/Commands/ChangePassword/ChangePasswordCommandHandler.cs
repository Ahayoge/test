using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Account.Commands.ChangePassword;

public class ChangePasswordCommandHandler(UserManager<User> userManager) : ICommandHandler<ChangePasswordCommand>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Model.Email);

        if (user is null)
        {
            return UserErrors.NotFoundByEmail(request.Model.Email);
        }
        
        var isCorrectPassword = await userManager.CheckPasswordAsync(user, request.Model.OldPassword);

        if (isCorrectPassword is false)
        {
            return UserErrors.InvalidPassword();
        }
        
        user.PasswordHash = userManager.PasswordHasher.HashPassword(user, request.Model.NewPassword);
        var result = await userManager.UpdateAsync(user);
        
        if (result.Succeeded is false)
        {
            return UserErrors.UpdateError(result.Errors);    
        }
        
        return Result.Success();
    }
}