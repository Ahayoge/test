using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.HeatConsumers.Models;

namespace InpadStoreServer.UseCases.HeatConsumers.Commands.AddHeatConsumer;

internal sealed class AddHeatConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<AddHeatConsumerCommand, HeatConsumerModel>
{
    public async Task<Result<HeatConsumerModel>> Handle(AddHeatConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.WarmSectionId, cancellationToken) is not {} warmSection)
            return WarmSectionErrors.NotFound(request.Model.WarmSectionId);
        
        var consumer = mapper.Map<HeatConsumer>(request.Model);
        consumer.Calculate();
        warmSection.HeatConsumers.Add(consumer);
        unitOfWork.WarmSectionRepository.Update(warmSection);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<HeatConsumerModel>(consumer);
    }
}