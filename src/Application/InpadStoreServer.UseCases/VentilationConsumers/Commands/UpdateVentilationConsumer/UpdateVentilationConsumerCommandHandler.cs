using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.VentilationConsumers.Models;

namespace InpadStoreServer.UseCases.VentilationConsumers.Commands.UpdateVentilationConsumer;

internal sealed class UpdateVentilationConsumerCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper): ICommandHandler<UpdateVentilationConsumerCommand, VentilationConsumerModel>
{
    public async Task<Result<VentilationConsumerModel>> Handle(UpdateVentilationConsumerCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.VentilationConsumerRepository.GetByIdAsync(request.Model.Id, cancellationToken) is not { } consumer)
            return VentilationConsumerErrors.NotFound(request.Model.Id);
        
        if (await unitOfWork.WarmSectionRepository.GetByIdAsync(request.Model.WarmSectionId, cancellationToken) is not { } section)
            return WarmSectionErrors.NotFound(request.Model.WarmSectionId);
        
        mapper.Map(request.Model, consumer);
        section.Update(consumer);
        unitOfWork.VentilationConsumerRepository.Update(consumer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<VentilationConsumerModel>(consumer);
    }
}