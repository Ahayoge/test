using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmRegions.Models;

public class CreateWarmRegionModel
{
    public required string Name { get; set; }
    public required string State { get; set; }
    public int Temperature { get; set; }
}

public class CreateWarmRegionModelProfile : Profile
{
    public CreateWarmRegionModelProfile()
    {
        CreateMap<CreateWarmRegionModel, WarmRegion>();
    }
}