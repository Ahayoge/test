using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.VentilationConsumers.Models;

public class UpdateVentilationConsumerModel
{
    public Guid Id { get; set; }
    public Guid WarmSectionId { get; set; }
    public required string CustomName { get; set; }
    public int To { get; set; }
    public int Ti { get; set; }
    public double Q { get; set; }
}

public class UpdateVentilationConsumerModelProfile : Profile
{
    public UpdateVentilationConsumerModelProfile()
    {
        CreateMap<UpdateVentilationConsumerModel, VentilationConsumer>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.WarmSectionId, opt => opt.Ignore());
    }
}