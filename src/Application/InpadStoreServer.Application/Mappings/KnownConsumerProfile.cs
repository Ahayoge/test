using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.Application.Mappings;

public class KnownConsumerProfile : Profile
{
    public KnownConsumerProfile()
    {
        CreateMap<KnownConsumer, Consumer>()
            .ForMember(dest => dest.MeasureUnit, opt => opt.MapFrom(x => x.PowerMeasureUnit))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Uid, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdateDate, opt => opt.Ignore())
            .ForMember(dest => dest.InstalledCapacityPerUnit, opt => opt.Ignore());
    }
}