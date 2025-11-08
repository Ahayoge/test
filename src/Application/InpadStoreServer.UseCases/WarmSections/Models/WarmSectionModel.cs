using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmSections.Models;

public class WarmSectionModel
{
    public Guid Id { get; set; }
    public Guid WarmSubjectId { get; set; }
    public required string Name { get; set; }
    public int Floors { get; set; }
}

public class WarmSectionModelProfile : Profile
{
    public WarmSectionModelProfile()
    {
        CreateMap<WarmSection, WarmSectionModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid))
            .ForMember(x => x.WarmSubjectId, opt => opt.MapFrom(x => x.Subject.Uid));
    }
}