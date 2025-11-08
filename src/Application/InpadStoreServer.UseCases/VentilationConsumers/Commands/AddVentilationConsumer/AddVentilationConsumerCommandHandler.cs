using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.VentilationConsumers.Models;

namespace InpadStoreServer.UseCases.VentilationConsumers.Commands.AddVentilationConsumer;

internal sealed class AddVentilationConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<AddVentilationConsumerCommand, VentilationConsumerModel>
{
    public async Task<Result<VentilationConsumerModel>> Handle(AddVentilationConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.WarmSectionId, cancellationToken) is not {} warmSection)
            return WarmSectionErrors.NotFound(request.Model.WarmSectionId);
        
        var consumer = mapper.Map<VentilationConsumer>(request.Model);
        consumer.Calculate();
        warmSection.VentilationConsumers.Add(consumer);
        unitOfWork.WarmSectionRepository.Update(warmSection);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<VentilationConsumerModel>(consumer);
    }
}