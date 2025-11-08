using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.WarmSubjects.Commands.DeleteWarmSubject;

internal sealed class DeleteWarmSubjectCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteWarmSubjectCommand>
{
    public async Task<Result> Handle(DeleteWarmSubjectCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSubjectRepository.GetByIdAsync(request.WarmSubjectId, cancellationToken) is null)
            return WarmSubjectErrors.NotFound(request.WarmSubjectId);
        
        await unitOfWork.WarmSubjectRepository.DeleteByIdAsync(request.WarmSubjectId, cancellationToken);
        return Result.Success();
    }
}