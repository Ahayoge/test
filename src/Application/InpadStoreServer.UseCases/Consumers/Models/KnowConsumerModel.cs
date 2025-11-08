using System.Text.Json.Serialization;
using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class KnownConsumerModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public double InstalledCapacityPerUnit { get; set; }
    public double Cosj { get; set; }
    public required string PowerMeasureUnit { get; set; }
    public required string QuantityMeasureUnit { get; set; }
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ConsumerType ConsumerType { get; set; }
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ConsumerGroup ConsumerGroup { get; set; }
}

public class KnownConsumerModelProfile : Profile
{
    public KnownConsumerModelProfile()
    {
        CreateMap<KnownConsumer, KnownConsumerModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Uid));
    }
}