using System.Text.Json.Serialization;
using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class ConsumerGroupModel
{
    public required string Name { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ConsumerGroup ConsumerGroup { get; set; }
}

public class ConsumerGroupModelProfile : Profile
{
    public ConsumerGroupModelProfile()
    {
        CreateMap<MaxMismatchFactorGroup, ConsumerGroupModel>();
    }
}