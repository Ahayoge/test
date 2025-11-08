using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmSections.Models;

public class CreateWarmSectionModel
{
    public Guid WarmSubjectId { get; set; }
    public required string Name { get; set; }
    public int Floors { get; set; }
}

public class CreateWarmSectionModelProfile : Profile
{
    public CreateWarmSectionModelProfile()
    {
        CreateMap<CreateWarmSectionModel, WarmSection>()
            .ForMember(x => x.SubjectId, opt => opt.Ignore());
    }
}