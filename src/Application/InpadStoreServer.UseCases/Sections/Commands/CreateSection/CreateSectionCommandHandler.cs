using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Commands.CreateSection;

internal sealed class CreateSectionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : ICommandHandler<CreateSectionCommand, SectionModel>
{
    private const int DefaultInputNumber = 1;
    
    public async Task<Result<SectionModel>> Handle(CreateSectionCommand request, CancellationToken cancellationToken)
    {
        var sectionModel = request.Model.Section;
        var subject = await unitOfWork.SubjectRepository.GetByIdAsync(sectionModel.SubjectId, cancellationToken).ConfigureAwait(false);

        if (subject is null)
            return SubjectErrors.NotFound(sectionModel.SubjectId);
        
        var section = mapper.Map<Section>(sectionModel);
        section.Inputs.Add(Input.Create(DefaultInputNumber));
        subject.Sections.Add(section);
        
        unitOfWork.SubjectRepository.Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SectionModel>(section);
    }
}