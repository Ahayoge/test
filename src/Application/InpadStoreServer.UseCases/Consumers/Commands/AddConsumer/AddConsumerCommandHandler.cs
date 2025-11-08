using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.AddConsumer;

internal sealed class AddConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<AddConsumerCommand, ConsumerModel>
{
    public async Task<Result<ConsumerModel>> Handle(AddConsumerCommand request, CancellationToken cancellationToken)
    {
        var section = await unitOfWork.SectionRepository.GetByIdAsync(request.Model.SectionId, cancellationToken).ConfigureAwait(false);
        
        if (section is null)
            return SectionErrors.NotFound(request.Model.SectionId);
        
        var knownConsumer = await unitOfWork.KnownConsumerRepository
            .GetByIdAsync(request.Model.KnownConsumerId, cancellationToken)
            .ConfigureAwait(false);

        if (knownConsumer is null)
            return ConsumerErrors.NotFound(request.Model.KnownConsumerId);

        var consumer = mapper.Map<Consumer>(knownConsumer);
        mapper.Map(request.Model, consumer);
        section.Add(consumer);
        
        unitOfWork.SectionRepository.Update(section);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        
        return mapper.Map<ConsumerModel>(consumer);
    }
}