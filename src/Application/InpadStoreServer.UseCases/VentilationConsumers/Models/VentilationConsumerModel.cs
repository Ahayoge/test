using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.VentilationConsumers.Models;

public class VentilationConsumerModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CustomName { get; set; } = string.Empty;
    public double QkW { get; set; }
    public double QGcal { get; set; }
}

public class VentilationConsumerModelProfile : Profile
{
    public VentilationConsumerModelProfile()
    {
        CreateMap<VentilationConsumer, VentilationConsumerModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid));
    }
}