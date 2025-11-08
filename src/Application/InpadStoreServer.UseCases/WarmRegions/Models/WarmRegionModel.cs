using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmRegions.Models;

public class WarmRegionModel
{
    public required string Name { get; set; }
    public required string State { get; set; }
    public int Temperature { get; set; }
}

public class WarmRegionModelProfile : Profile
{
    public WarmRegionModelProfile()
    {
        CreateMap<WarmRegion, WarmRegionModel>();
    }
}