using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.HeatConsumers.Models;

public class AddHeatConsumerModel
{
    public Guid WarmSectionId { get; set; }
    public required string Name { get; set; }
    public required string CustomName { get; set; }
    public int Floors { get; set; }
    public int T { get; set; }
    public double Area { get; set; }
    public int Bathrooms { get; set; }
}

public class AddHotConsumerModelProfile : Profile
{
    public AddHotConsumerModelProfile()
    {
        CreateMap<AddHeatConsumerModel, HeatConsumer>()
            .ForMember(x => x.WarmSectionId, opt => opt.Ignore());
    }
}