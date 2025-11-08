using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.WarmSubjects.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.WarmSubjects.Commands.CreateWarmSubject;

internal sealed class CreateWarmSubjectCommandHandler(
    UserManager<User> userManager,
    IIdentityService identityService,
    IMapper mapper): ICommandHandler<CreateWarmSubjectCommand, WarmSubjectModel>
{
    public async Task<Result<WarmSubjectModel>> Handle(CreateWarmSubjectCommand request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();

        if (await userManager.FindByIdAsync(userId.ToString()).ConfigureAwait(false) is not { } user)
            return UserErrors.NotFound(userId);
        
        var warmSubject = mapper.Map<WarmSubject>(request.Model);
        user.WarmSubjects.Add(warmSubject);
        var result = await userManager.UpdateAsync(user).ConfigureAwait(false);

        if (result.Succeeded is false)
            return UserErrors.UpdateError(result.Errors);
        
        return mapper.Map<WarmSubjectModel>(warmSubject);
    }
}