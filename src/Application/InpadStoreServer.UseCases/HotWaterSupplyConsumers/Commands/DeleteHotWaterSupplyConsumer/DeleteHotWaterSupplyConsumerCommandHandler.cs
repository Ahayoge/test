using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.DeleteHotWaterSupplyConsumer;

internal sealed class DeleteHotWaterSupplyConsumerCommandHandler(
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteHotWaterSupplyConsumerCommand>
{
    public async Task<Result> Handle(DeleteHotWaterSupplyConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.HotWaterSupplyConsumerRepository.GetByIdAsync(request.Id, cancellationToken) is null)
            return HotWaterSupplyConsumerErrors.NotFound(request.Id);
        
        await unitOfWork.HotWaterSupplyConsumerRepository.DeleteByIdAsync(request.Id, cancellationToken);
        return Result.Success();
    }
}