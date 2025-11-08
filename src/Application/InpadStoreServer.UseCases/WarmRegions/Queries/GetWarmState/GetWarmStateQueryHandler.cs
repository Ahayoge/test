using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.WarmRegions.Queries.GetWarmState;

internal sealed class GetWarmStateQueryHandler(IUnitOfWork unitOfWork) : IQueryHandler<GetWarmStateQuery, PagedList<string>>
{
    public async Task<Result<PagedList<string>>> Handle(GetWarmStateQuery request, CancellationToken cancellationToken)
    {
        var warmRegionQuery = unitOfWork.WarmRegionRepository.GetAll();
        var query = request.Query;
        if (string.IsNullOrWhiteSpace(query.Name) is false)
        {
            warmRegionQuery = warmRegionQuery.Where(x => x.State.ToLower().Contains(query.Name.ToLower()));
        }

        var responseQuery = warmRegionQuery.Select(x => x.State).Distinct();
        
        return await PagedList<string>
            .CreatAsync(responseQuery, query.Page, query.PageSize)
            .ConfigureAwait(false);
    }
}