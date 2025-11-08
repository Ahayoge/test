using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Queries.GetConsumerById;

internal sealed class GetConsumerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IQueryHandler<GetConsumerByIdQuery, ConsumerModel>
{
    public async Task<Result<ConsumerModel>> Handle(GetConsumerByIdQuery request, CancellationToken cancellationToken)
    {
        var consumer = await unitOfWork.ConsumerRepository
            .GetByIdAsync(request.ConsumerId, cancellationToken)
            .ConfigureAwait(false);
        
        if (consumer is null)
            return ConsumerErrors.NotFound(request.ConsumerId);
        
        return mapper.Map<ConsumerModel>(consumer);
    }
}