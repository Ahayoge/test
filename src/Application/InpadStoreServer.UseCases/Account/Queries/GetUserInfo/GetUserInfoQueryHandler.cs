using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Account.Queries.GetUserInfo;

internal sealed class GetUserInfoQueryHandler(
    UserManager<User> userManager,
    IIdentityService identityService,
    IMapper mapper)
    : IQueryHandler<GetUserInfoQuery, UserAccountModel>
{
    public async Task<Result<UserAccountModel>> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            return UserErrors.NotFound(userId);
        
        return mapper.Map<UserAccountModel>(user);
    }
}