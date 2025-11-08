using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class CustomConsumerModel
{
    public Guid SubjectId {get; set;}
    public Guid SectionId { get; set; }
    public required string Name { get; set; }
    public double Quantity { get; set; }
    public double InstalledCapacityPerUnit { get; set; }
    public double Cosj { get; set; }
    public required string MeasureUnit { get; set; }
    public ConsumerType ConsumerType { get; set; }
    public ConsumerGroup ConsumerGroup { get; set; }
    public ConsumerCategory ConsumerCategory { get; set; }
}

public class CustomConsumerModelProfile : Profile
{
    public CustomConsumerModelProfile()
    {
        CreateMap<CustomConsumerModel, KnownConsumer>()
            .ForMember(x => x.QuantityMeasureUnit, m => m.MapFrom(x => x.MeasureUnit))
            .ForMember(x => x.SubjectId, m => m.Ignore());
        CreateMap<CreateConsumerModel, Consumer>()
            .ForMember(x => x.SectionId, x => x.Ignore());
    }
}