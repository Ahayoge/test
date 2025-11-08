using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.UseCases.Sections.Models;

public class SectionModel
{
    public Guid Id { get; set; }
    public Guid SubjectId { get; set; }
    public required string Name { get; set; }
    public double PowerLimit { get; set; }
    public int Floors { get; set; }
}

public class SectionModelProfile : Profile
{
    public SectionModelProfile()
    {
        CreateMap<Section, SectionModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid))
            .ForMember(x => x.SubjectId, opt => opt.MapFrom(x => x.Subject.Uid));

        CreateMap<SectionModel, Section>()
            .ForMember(x => x.SubjectId, opt => opt.Ignore())
            .ForMember(x => x.Id, opt => opt.Ignore());
    }
}