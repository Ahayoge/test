using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler(UserManager<User> userManager) : ICommandHandler<ResetPasswordCommand>
{
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Model.Email);

        if (user is null)
            return UserErrors.NotFoundByEmail(request.Model.Email);

        var result = await userManager.ResetPasswordAsync(user, request.Model.Token, request.Model.Password);
        
        if (result.Succeeded is false)
            return UserErrors.ResetPassword(string.Join(", ", result.Errors.Select(s => s.Description)));

        return Result.Success();
    }
}