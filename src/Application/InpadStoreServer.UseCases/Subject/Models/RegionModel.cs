using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.UseCases.Subject.Models;

public class RegionModel
{
    public required string Name { get; set; }
    public double CorrectionFactor { get; set; }
    public required string DisplayName { get; set; }
}

public class RegionModelProfile : Profile
{
    public RegionModelProfile()
    {
        CreateMap<Region, RegionModel>();
    }
}