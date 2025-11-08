using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class CreateConsumerModel
{
    public Guid SectionId { get; set; }
    public Guid KnownConsumerId { get; set; }
    public required string CustomName { get; set; }
    public double Quantity { get; set; }
    public double InstalledCapacityPerUnit { get; set; }
}

public class CreateConsumerModelProfile : Profile
{
    public CreateConsumerModelProfile()
    {
        CreateMap<CreateConsumerModel, Consumer>()
            .ForMember(dest => dest.SectionId, opt => opt.Ignore());
    }
}