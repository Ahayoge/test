using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.WarmSubjects.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.WarmSubjects.Queries.GetWarmSubjects;

internal sealed class GetWarmSubjectsQueryHandler(
    UserManager<User> userManager,
    IIdentityService identityService,
    IMapper mapper) : IQueryHandler<GetWarmSubjectsQuery, List<WarmSubjectModel>>
{
    public async Task<Result<List<WarmSubjectModel>>> Handle(GetWarmSubjectsQuery request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();
        
        if (await userManager.FindByIdAsync(userId.ToString()).ConfigureAwait(false) is not { } user)
            return UserErrors.NotFound(userId);

        var warmSubjects = user.WarmSubjects
            .OrderByDescending(x => x.CreatedAt)
            .Select(mapper.Map<WarmSubjectModel>)
            .ToList();
        
        return Result<List<WarmSubjectModel>>.Success(warmSubjects);
    }
}