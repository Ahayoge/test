using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Factories;

namespace InpadStoreServer.UseCases.Consumers.Commands.CreateCustomConsumer;

public class CreateCustomConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<CreateCustomConsumerCommand>
{
    public async Task<Result> Handle(CreateCustomConsumerCommand request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository.GetByIdAsync(request.Model.SubjectId, cancellationToken);
        
        if (subject is null)
        {
            return SubjectErrors.NotFound(request.Model.SubjectId);    
        }
        
        var knownConsumer = mapper.Map<KnownConsumer>(request.Model);
        subject.CustomConsumers.Add(knownConsumer);

        var section = subject.Sections.FirstOrDefault(x => x.Uid == request.Model.SectionId);

        if (section is null)
        { 
            return SectionErrors.NotFound(request.Model.SectionId);
        }
        
        var consumer = ConsumerFactory.Create(request.Model);
        section.Add(consumer);
        
        unitOfWork.SubjectRepository.Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}