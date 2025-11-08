using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.HeatConsumers.Models;

public class UpdateHeatConsumerModel
{
    public Guid Id { get; set; }
    public Guid WarmSectionId { get; set; }
    public required string CustomName { get; set; }
    public int Floors { get; set; }
    public int T { get; set; }
    public double Area { get; set; }
    public int Bathrooms { get; set; }
}

public class UpdateHeatConsumerModelProfile : Profile
{
    public UpdateHeatConsumerModelProfile()
    {
        CreateMap<UpdateHeatConsumerModel, HeatConsumer>()
            .ForMember(x => x.Id, x => x.Ignore())
            .ForMember(x => x.WarmSectionId, x => x.Ignore());
    }
}