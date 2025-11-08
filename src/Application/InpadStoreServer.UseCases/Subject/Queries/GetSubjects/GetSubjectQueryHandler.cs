using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Subject.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Subject.Queries.GetSubjects;

public class GetSubjectQueryHandler(
    UserManager<User> userManager,
    IIdentityService identityService,
    IMapper mapper)
    : IQueryHandler<GetSubjectsQuery, IEnumerable<SubjectModel>>
{
    public async Task<Result<IEnumerable<SubjectModel>>> Handle(
        GetSubjectsQuery request, 
        CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();
        var user = await userManager.FindByIdAsync(userId.ToString()).ConfigureAwait(false);

        if (user is null)
        {
            return UserErrors.NotFound(userId);
        }
        
        var subjects = user.Subjects
            .OrderByDescending(x => x.CreatedAt)
            .Select(mapper.Map<SubjectModel>);
        return Result<IEnumerable<SubjectModel>>.Success(subjects);
    }
}