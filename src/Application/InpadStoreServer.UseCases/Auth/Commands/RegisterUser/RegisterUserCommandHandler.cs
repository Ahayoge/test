using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Factories;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.RegisterUser;

internal sealed class RegisterUserCommandHandler(
    UserManager<User> userManager,
    IUserService userService,
    IEmailManager emailManager)
    : ICommandHandler<RegisterUserCommand>
{
    public async Task<Result> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Model.Email).ConfigureAwait(false) is not null)
            return UserErrors.SameUser;
    
        var user = UserFactory.Create(request.Model);
        user.PasswordHash = userManager.PasswordHasher.HashPassword(user, request.Model.Password);
    
        var result = await userManager.CreateAsync(user).ConfigureAwait(false);
        if (result.Succeeded is false)
            return UserErrors.CreateError(result.Errors);
        
        await userService.AddRoleIfNotExists(user, nameof(UserRole.User)).ConfigureAwait(false);
        
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user).ConfigureAwait(false);
        await emailManager.QueueEmailVerificationMessage(user, token).ConfigureAwait(false);
        return Result.Success();
    }
}