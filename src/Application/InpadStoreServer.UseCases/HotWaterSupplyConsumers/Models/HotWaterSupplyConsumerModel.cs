using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

public class HotWaterSupplyConsumerModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CustomName { get; set; } = string.Empty;
    public double QkW { get; set; }
    public double QGcal { get; set; }
}

public class HotWaterSupplyConsumerProfile : Profile
{
    public HotWaterSupplyConsumerProfile()
    {
        CreateMap<HotWaterSupplyConsumer, HotWaterSupplyConsumerModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid));
    }
}