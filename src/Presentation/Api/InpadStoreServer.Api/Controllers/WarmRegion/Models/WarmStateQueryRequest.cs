using AutoMapper;
using InpadStoreServer.Api.Controllers.Consumer.Models;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.Api.Controllers.WarmRegion.Models;

/// <summary>
/// Warm state query request
/// </summary>
public class WarmStateQueryRequest : QueryRequest;

/// <summary>
/// Mapping rules for <see cref="WarmStateQueryRequest"/>
/// </summary>
public class WarmStateQueryResponseProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public WarmStateQueryResponseProfile()
    {
        CreateMap<WarmStateQueryRequest, WarmStateQueryModel>();
    }
}