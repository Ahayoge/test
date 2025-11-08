using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.HeatConsumers.Models;

namespace InpadStoreServer.UseCases.HeatConsumers.Commands.UpdateHeatConsumer;

internal sealed class UpdateHeatConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<UpdateHeatConsumerCommand, HeatConsumerModel>
{
    public async Task<Result<HeatConsumerModel>> Handle(UpdateHeatConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.HeatConsumerRepository.GetByIdAsync(request.Model.Id, cancellationToken) is not { } consumer)
            return HeatConsumerErrors.NotFound(request.Model.Id);
        
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.WarmSectionId, cancellationToken) is not { } section)
            return WarmSectionErrors.NotFound(request.Model.WarmSectionId);
        
        mapper.Map(request.Model, consumer);
        section.Update(consumer);
        unitOfWork.HeatConsumerRepository.Update(consumer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<HeatConsumerModel>(consumer);
    }
}