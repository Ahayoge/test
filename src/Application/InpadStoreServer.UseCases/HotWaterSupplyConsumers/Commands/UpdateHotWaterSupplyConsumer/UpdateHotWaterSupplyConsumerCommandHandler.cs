using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.UpdateHotWaterSupplyConsumer;

internal sealed class UpdateHotWaterSupplyConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<UpdateHotWaterSupplyConsumerCommand, HotWaterSupplyConsumerModel>
{
    public async Task<Result<HotWaterSupplyConsumerModel>> Handle(UpdateHotWaterSupplyConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.HotWaterSupplyConsumerRepository.GetByIdAsync(request.Model.Id, cancellationToken) is not { } consumer)
            return HotWaterSupplyConsumerErrors.NotFound(request.Model.Id);
        
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.WarmSectionId, cancellationToken) is not { } section)
            return WarmSectionErrors.NotFound(request.Model.Id);
        
        mapper.Map(request.Model, consumer);
        section.Update(consumer);
        unitOfWork.HotWaterSupplyConsumerRepository.Update(consumer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<HotWaterSupplyConsumerModel>(consumer);
    }
}