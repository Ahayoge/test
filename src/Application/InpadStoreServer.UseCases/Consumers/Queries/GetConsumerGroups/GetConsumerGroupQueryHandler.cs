using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Queries.GetConsumerGroups;

public class GetConsumerGroupQueryHandler(
    IUnitOfWork unitOfWork, 
    IMapper mapper) : IQueryHandler<GetConsumerGroupQuery, PagedList<ConsumerGroupModel>>
{
    public async Task<Result<PagedList<ConsumerGroupModel>>> Handle(GetConsumerGroupQuery request, CancellationToken cancellationToken)
    {
        var consumerGroupsQuery = unitOfWork.MaxMismatchFactorGroupRepository.GetAll();
        
        var query = request.Query;
        if (string.IsNullOrWhiteSpace(query.Name) is false)
        {
            consumerGroupsQuery = consumerGroupsQuery.Where(x => x.Name.ToLower().Contains(query.Name.ToLower()));
        }
        
        var responseQuery = consumerGroupsQuery.Select(x => mapper.Map<ConsumerGroupModel>(x));

        return await PagedList<ConsumerGroupModel>
            .CreatAsync(responseQuery, query.Page, query.PageSize)
            .ConfigureAwait(false);
    }
}