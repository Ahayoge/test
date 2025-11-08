using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Commands.CopyConsumer;

internal sealed class CopyConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<CopyConsumerCommand, ConsumerModel>
{
    public async Task<Result<ConsumerModel>> Handle(CopyConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.SectionRepository.GetByIdAsync(request.CopyConsumerModel.SectionId, cancellationToken) is not { } section)
            return SectionErrors.NotFound(request.CopyConsumerModel.SectionId);
        
        if(section.Consumers.FirstOrDefault(x => x.Uid == request.CopyConsumerModel.ConsumerId) is not { } consumer)
            return ConsumerErrors.NotFound(request.CopyConsumerModel.ConsumerId);

        var copyConsumer = consumer.CloneWithoutId();
        section.Add(copyConsumer);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        
        return mapper.Map<ConsumerModel>(copyConsumer); 
    }
}