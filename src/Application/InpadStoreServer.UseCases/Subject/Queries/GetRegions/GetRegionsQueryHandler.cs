using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Queries.GetRegions;

public class GetRegionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IQueryHandler<GetRegionsQuery, PagedList<RegionModel>>
{
    public async Task<Result<PagedList<RegionModel>>> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        var regionQuery = unitOfWork.RegionRepository.GetAll();
        var query = request.Query;
        if (string.IsNullOrWhiteSpace(query.Name) is false)
        {
            regionQuery = regionQuery.Where(x => x.DisplayName.ToLower().Contains(query.Name.ToLower()));
        }

        var responseQuery = regionQuery.Select(x => mapper.Map<RegionModel>(x));
        
        return await PagedList<RegionModel>
            .CreatAsync(responseQuery, query.Page, query.PageSize)
            .ConfigureAwait(false);
    }
}