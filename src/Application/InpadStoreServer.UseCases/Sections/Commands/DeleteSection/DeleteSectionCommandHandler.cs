using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.Sections.Commands.DeleteSection;

internal sealed class DeleteSectionCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<DeleteSectionCommand>
{
    public async Task<Result> Handle(DeleteSectionCommand request, CancellationToken cancellationToken)
    {
        var inputDevice = await unitOfWork.SectionRepository
            .GetByIdAsync(request.SectionId, cancellationToken)
            .ConfigureAwait(false);

        if (inputDevice is null)
            return SectionErrors.NotFound(request.SectionId);

        await unitOfWork.SectionRepository
            .DeleteByIdAsync(request.SectionId, cancellationToken)
            .ConfigureAwait(false);
        return Result.Success();
    }
}