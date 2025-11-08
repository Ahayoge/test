using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmSections.Models;

public class UpdateWarmSectionModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public int Floors { get; set; }
}

public class UpdateWarmSectionRequestProfile : Profile
{
    public UpdateWarmSectionRequestProfile()
    {
        CreateMap<UpdateWarmSectionModel, WarmSection>()
            .ForMember(x => x.Id, opt => opt.Ignore());
    }
}