using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.VentilationConsumers.Models;

public class AddVentilationConsumerModel
{
    public Guid WarmSectionId { get; set; }
    public required string Name { get; set; }
    public required string CustomName { get; set; }
    public int To { get; set; }
    public int Ti { get; set; }
    public double Q { get; set; }
}

public class AddVentilationConsumerProfile : Profile
{
    public AddVentilationConsumerProfile()
    {
        CreateMap<AddVentilationConsumerModel, VentilationConsumer>()
            .ForMember(x => x.WarmSectionId, opt => opt.Ignore());
    }
}