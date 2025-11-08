using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.UseCases.WarmSections.Commands.UpdateWarmSection;

internal sealed class UpdateWarmSectionCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<UpdateWarmSectionCommand, WarmSectionModel>
{
    public async Task<Result<WarmSectionModel>> Handle(UpdateWarmSectionCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.Id, cancellationToken) is not { } warmSection)
            return WarmSectionErrors.NotFound(request.Model.Id);
        
        mapper.Map(request.Model, warmSection);
        unitOfWork.WarmSectionRepository.Update(warmSection);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<WarmSectionModel>(warmSection);
    }
}