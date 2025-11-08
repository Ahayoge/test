using AutoMapper;
using InpadStoreServer.Api.Controllers.Consumer.Models;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.Api.Controllers.WarmRegion.Models;

/// <summary>
/// Warm region query request
/// </summary>
public class WarmRegionQueryRequest : QueryRequest;

/// <summary>
/// Mappings rules for <see cref="WarmRegionQueryRequest"/>
/// </summary>
public class WarmRegionQueryRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public WarmRegionQueryRequestProfile()
    {
        CreateMap<WarmRegionQueryRequest, WarmRegionQueryModel>();
    }
}