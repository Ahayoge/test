using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.Consumers.Commands.DeleteConsumer;

internal sealed class DeleteConsumerCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteConsumerCommand>
{
    public async Task<Result> Handle(DeleteConsumerCommand request, CancellationToken cancellationToken)
    {
        var consumer = await unitOfWork.ConsumerRepository
            .GetByIdAsync(request.ConsumerId, cancellationToken)
            .ConfigureAwait(false);

        if (consumer is null)
            return ConsumerErrors.NotFound(request.ConsumerId);

        await unitOfWork.ConsumerRepository
            .DeleteByIdAsync(request.ConsumerId, cancellationToken)
            .ConfigureAwait(false);
        return Result.Success();
    }
}