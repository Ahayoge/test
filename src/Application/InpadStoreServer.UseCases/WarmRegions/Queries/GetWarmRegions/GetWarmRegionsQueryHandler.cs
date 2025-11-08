using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.UseCases.WarmRegions.Queries.GetWarmRegions;

internal sealed class GetWarmRegionsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IQueryHandler<GetWarmRegionsQuery, PagedList<WarmRegionModel>>
{
    public async Task<Result<PagedList<WarmRegionModel>>> Handle(GetWarmRegionsQuery request, CancellationToken cancellationToken)
    {
        var warmRegionQuery = unitOfWork.WarmRegionRepository.GetAll();
        var query = request.Query;
        if (string.IsNullOrWhiteSpace(query.Name) is false)
        {
            warmRegionQuery = warmRegionQuery.Where(x => x.Name.ToLower().Contains(query.Name.ToLower()));
        }

        var responseQuery = warmRegionQuery.Select(x => mapper.Map<WarmRegionModel>(x));
        
        return await PagedList<WarmRegionModel>
            .CreatAsync(responseQuery, query.Page, query.PageSize)
            .ConfigureAwait(false);
    }
}