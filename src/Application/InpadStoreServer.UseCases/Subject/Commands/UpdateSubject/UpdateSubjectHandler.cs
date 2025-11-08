using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Subject.Models;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.UseCases.Subject.Commands.UpdateSubject;

internal sealed class UpdateSubjectHandler(
    IUnitOfWork unitOfWork,
    IIdentityService identityService,
    UserManager<User> userManager,
    IMapper mapper)
    : ICommandHandler<UpdateSubjectCommand, SubjectModel>
{
    public async Task<Result<SubjectModel>> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserIdentity();
        var user = await userManager.FindByIdAsync(userId.ToString()).ConfigureAwait(false);

        if (user is null)
        {
            return UserErrors.NotFound(userId);
        }

        var subject = await unitOfWork.SubjectRepository
            .GetByIdAsync(request.Model.Id, cancellationToken)
            .ConfigureAwait(false);

        if (subject is null)
        {
            return SubjectErrors.NotFound(request.Model.Id);
        }

        mapper.Map(request.Model, subject);
        unitOfWork.SubjectRepository.Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SubjectModel>(subject);
    }
}