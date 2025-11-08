using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.WarmSections.Commands.DeleteWarmSection;

internal sealed class DeleteWarmSectionCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteWarmSectionCommand>
{
    public async Task<Result> Handle(DeleteWarmSectionCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.WarmSectionId, cancellationToken) is null)
            return WarmSectionErrors.NotFound(request.WarmSectionId);
        
        await unitOfWork.WarmSectionRepository.DeleteByIdAsync(request.WarmSectionId, cancellationToken);
        return Result.Success();
    }
}