using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Providers;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.UseCases.Auth.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Commands.Login;

internal sealed class LoginCommandHandler(
    UserManager<User> userManager,
    IUserService userService,
    IJwtProvider jwtProvider,
    IMapper mapper,
    JwtSettings jwtSettings,
    ILicenseService licenseService)
    : ICommandHandler<LoginCommand, AuthModel>
{
    public async Task<Result<AuthModel>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Model.Email).ConfigureAwait(false) is not { } user)
            return UserErrors.LoginError();
        
        var isCorrectPassword = await userManager.CheckPasswordAsync(user, request.Model.Password);
        
        if (user.EmailConfirmed is false || isCorrectPassword is false)
            return UserErrors.LoginError();
        
        await userService.AddRoleIfNotExists(user, nameof(UserRole.User)); // Temporary crutch for adding the Member role during login
        
        var authModel = new AuthModel
        {
            AccessToken = await jwtProvider.GenerateAccessToken(user),
            RefreshToken = jwtProvider.GenerateRefreshToken(),
            User = mapper.Map<UserAccountModel>(user)
        };

        if (await licenseService.HasValidLicense(user.Id) is false)
            return UserErrors.LicenseIsInvalid();
        
        user.UpdateRefreshToken(authModel.RefreshToken, DateTime.Now.AddDays(jwtSettings.RefreshTokenExpiryDurationDays));
        await userManager.UpdateAsync(user).ConfigureAwait(false);
        return authModel;
    }
}