using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.Subject.Commands.DeleteSubject;

public class DeleteSubjectHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteSubjectCommand>
{
    public async Task<Result> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository
            .GetByIdAsync(request.SubjectId, cancellationToken)
            .ConfigureAwait(false);

        if (subject is null)
        {
            return SubjectErrors.NotFound(request.SubjectId);
        }

        await unitOfWork.SubjectRepository
            .DeleteByIdAsync(request.SubjectId, cancellationToken)
            .ConfigureAwait(false);
        return Result.Success();
    }
}