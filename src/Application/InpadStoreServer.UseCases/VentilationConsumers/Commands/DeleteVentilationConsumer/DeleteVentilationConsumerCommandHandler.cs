using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.VentilationConsumers.Commands.DeleteVentilationConsumer;

internal sealed class DeleteVentilationConsumerCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteVentilationConsumerCommand>
{
    public async Task<Result> Handle(DeleteVentilationConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.VentilationConsumerRepository.GetByIdAsync(request.Id, cancellationToken) is null)
            return VentilationConsumerErrors.NotFound(request.Id);
        
        await unitOfWork.VentilationConsumerRepository.DeleteByIdAsync(request.Id, cancellationToken);
        return Result.Success();
    }
}