using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

public class AddHotWaterSupplyConsumerModel
{
    public Guid WarmSectionId { get; set; }
    public required string Name { get; set; }
    public required string CustomName { get; set; }
    public int Th { get; set; } = 65;
    public int Tc { get; set; } = 5;
    public double QHour { get; set; }
}

public class CreateHotWaterSupplyConsumerModelProfile : Profile
{
    public CreateHotWaterSupplyConsumerModelProfile()
    {
        CreateMap<AddHotWaterSupplyConsumerModel, HotWaterSupplyConsumer>()
            .ForMember(x => x.WarmSectionId, opt => opt.Ignore());
    }
}