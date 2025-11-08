using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Subject.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Subject.Commands.CreateSubject;

internal sealed class CreateSubjectHandler(
    UserManager<User> userManager,
    IIdentityService identityService,
    IMapper mapper)
    : ICommandHandler<CreateSubjectCommand, SubjectModel>
{
    public async Task<Result<SubjectModel>> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();
        var user = await userManager.FindByIdAsync(userId.ToString()).ConfigureAwait(false);

        if (user is null)
        {
            return UserErrors.NotFound(userId);
        }

        var subject = mapper.Map<Domain.Subject>(request.Model);
        user.Subjects.Add(subject);
        await userManager.UpdateAsync(user).ConfigureAwait(false);
        
        return mapper.Map<SubjectModel>(subject);
    }
}