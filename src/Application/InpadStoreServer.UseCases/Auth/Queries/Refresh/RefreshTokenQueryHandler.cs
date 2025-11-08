using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Providers;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.UseCases.Auth.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Auth.Queries.Refresh;

internal sealed class RefreshTokenQueryHandler(
    UserManager<User> userManager,
    IJwtProvider jwtProvider,
    IMapper mapper,
    JwtSettings jwtSettings)
    : IQueryHandler<RefreshTokenQuery, AuthModel>
{
    public async Task<Result<AuthModel>> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId).ConfigureAwait(false);

        if (user is null || user.HasValidRefreshToken(request.RefreshToken) is false)
            return UserErrors.RefreshError();
        
        var authModel = new AuthModel
        {
            AccessToken = await jwtProvider.GenerateAccessToken(user),
            RefreshToken = jwtProvider.GenerateRefreshToken(),
            User = mapper.Map<UserAccountModel>(user)
        };
        
        user.UpdateRefreshToken(authModel.RefreshToken, DateTime.Now.AddDays(jwtSettings.RefreshTokenExpiryDurationDays));
        await userManager.UpdateAsync(user).ConfigureAwait(false);
        return authModel;
    }
}