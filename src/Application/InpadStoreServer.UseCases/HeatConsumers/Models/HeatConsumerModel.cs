using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.HeatConsumers.Models;

public class HeatConsumerModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string CustomName { get; set; }
    public double QkW { get; set; }
    public double QGcal { get; set; }
}

public class HeatConsumerModelProfile : Profile
{
    public HeatConsumerModelProfile()
    {
        CreateMap<HeatConsumer, HeatConsumerModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid));
    }
}