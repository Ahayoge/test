using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Sections.Models;

public class SectionInfoModel
{
    public Guid Id { get; set; }
    public Guid SubjectId { get; set; }
    public required string Name { get; set; }
    public double PowerLimit { get; set; }
    public double Floors { get; set; }
    public List<ConsumerModel> Consumers { get; set; } = [];
}

public class SectionInfoModelProfile : Profile
{
    public SectionInfoModelProfile()
    {
        CreateMap<Section, SectionInfoModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid))
            .ForMember(x => x.SubjectId, opt => opt.MapFrom(x => x.Subject.Uid));
    }
}