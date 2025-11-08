using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Commands.UpdateSection;

internal sealed class UpdateSectionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : ICommandHandler<UpdateSectionCommand, SectionModel>
{
    public async Task<Result<SectionModel>> Handle(UpdateSectionCommand request, CancellationToken cancellationToken)
    {
        var section = await unitOfWork.SectionRepository
            .GetByIdAsync(request.Model.Id, cancellationToken)
            .ConfigureAwait(false);

        if (section is null)
            return SectionErrors.NotFound(request.Model.Id);

        mapper.Map(request.Model, section);
        unitOfWork.SectionRepository.Update(section);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SectionModel>(section);
    }
}