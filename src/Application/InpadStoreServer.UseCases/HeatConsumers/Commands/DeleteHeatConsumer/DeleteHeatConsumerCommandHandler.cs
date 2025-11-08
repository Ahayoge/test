using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.HeatConsumers.Commands.DeleteHeatConsumer;

internal sealed class DeleteHeatConsumerCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteHeatConsumerCommand>
{
    public async Task<Result> Handle(DeleteHeatConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.HeatConsumerRepository.GetByIdAsync(request.Id, cancellationToken) is null)
            return HeatConsumerErrors.NotFound(request.Id);
        
        await unitOfWork.HeatConsumerRepository.DeleteByIdAsync(request.Id, cancellationToken);
        return Result.Success();
    }
}