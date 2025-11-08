using AutoMapper;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.Api.Controllers.Subject.Models;

/// <summary>
/// Region query request
/// </summary>
public class RegionQueryRequest : QueryRequest;

/// <summary>
/// Mapping rules for <see cref="RegionQueryRequest"/>
/// </summary>
public class RegionQueryRequestProfile : Profile
{
    /// <summary>
    /// Ctor for <see cref="RegionQueryRequestProfile"/>
    /// </summary>
    public RegionQueryRequestProfile()
    {
        CreateMap<RegionQueryRequest, RegionQueryModel>();
    }
} 