using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.UseCases.WarmSections.Commands.CreateWarmSection;

internal sealed class CreateWarmSectionCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<CreateWarmSectionCommand, WarmSectionModel>
{
    public async Task<Result<WarmSectionModel>> Handle(CreateWarmSectionCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSubjectRepository.GetByIdAsync(request.Model.WarmSubjectId, cancellationToken) is not { } subject)
            return WarmSubjectErrors.NotFound(request.Model.WarmSubjectId);
        
        var warmSection = mapper.Map<WarmSection>(request.Model);
        subject.Sections.Add(warmSection);
        unitOfWork.WarmSubjectRepository.Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WarmSectionModel>(warmSection);
    }
}