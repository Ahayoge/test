using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.AddHotWaterSupplyConsumer;

internal sealed class AddHotWaterSupplyConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<AddHotWaterSupplyConsumerCommand, HotWaterSupplyConsumerModel>
{
    public async Task<Result<HotWaterSupplyConsumerModel>> Handle(AddHotWaterSupplyConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.WarmSectionId, cancellationToken) is not { } warmSection) 
            return WarmSectionErrors.NotFound(request.Model.WarmSectionId);
        
        var consumer = mapper.Map<HotWaterSupplyConsumer>(request.Model);
        consumer.Calculate();
        warmSection.HotWaterSupplyConsumers.Add(consumer);
        unitOfWork.WarmSectionRepository.Update(warmSection);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return mapper.Map<HotWaterSupplyConsumerModel>(consumer);
    }
}