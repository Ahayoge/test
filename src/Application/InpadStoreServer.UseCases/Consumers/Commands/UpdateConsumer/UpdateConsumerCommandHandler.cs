using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.UpdateConsumer;

internal sealed class UpdateConsumerCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : ICommandHandler<UpdateConsumerCommand, ConsumerModel>
{
    public async Task<Result<ConsumerModel>> Handle(UpdateConsumerCommand request, CancellationToken cancellationToken)
    {
        var model = request.Model;
        
        var consumer = await unitOfWork.ConsumerRepository
            .GetByIdAsync(model.Id, cancellationToken)
            .ConfigureAwait(false);

        if (consumer is null)
            return ConsumerErrors.NotFound(model.Id);
        
        var section = await unitOfWork.SectionRepository
            .GetByIdAsync(model.SectionId, cancellationToken)
            .ConfigureAwait(false);

        if (section is null)
            return SectionErrors.NotFound(model.SectionId);
        
        if (model.KnownConsumerId.HasValue)
        {
            var knownConsumer = await unitOfWork.KnownConsumerRepository
                .GetByIdAsync(model.KnownConsumerId.Value, cancellationToken)
                .ConfigureAwait(false);
            mapper.Map(knownConsumer, consumer);
        }
        
        mapper.Map(model, consumer);
        section.Update(consumer);
        unitOfWork.ConsumerRepository.Update(consumer);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return mapper.Map<ConsumerModel>(consumer);
    }
}