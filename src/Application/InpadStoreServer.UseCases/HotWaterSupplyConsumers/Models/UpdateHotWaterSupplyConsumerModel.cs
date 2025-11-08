using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

public class UpdateHotWaterSupplyConsumerModel
{
    public Guid Id { get; set; }
    public Guid WarmSectionId { get; set; }
    public required string CustomName { get; set; }
    public int Th { get; set; } = 65;
    public int Tc { get; set; } = 5;
    public double QHour { get; set; }
}

public class UpdateHotWaterSupplyConsumerModelProfile : Profile
{
    public UpdateHotWaterSupplyConsumerModelProfile()
    {
        CreateMap<UpdateHotWaterSupplyConsumerModel, HotWaterSupplyConsumer>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.WarmSectionId, opt => opt.Ignore());
    }
}