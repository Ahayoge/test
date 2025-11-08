using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class UpdateConsumerModel
{
    public Guid Id { get; set; }
    public Guid SectionId { get; set; }
    public Guid? KnownConsumerId { get; set; }
    public required string CustomName { get; set; }
    public double Quantity { get; set; }
    public double InstalledCapacityPerUnit { get; set; }
}

public class UpdateConsumerModelProfile : Profile
{
    public UpdateConsumerModelProfile()
    {
        CreateMap<UpdateConsumerModel, Consumer>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.SectionId, opt => opt.Ignore());
    }
}