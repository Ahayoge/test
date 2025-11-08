using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.UseCases.HeatConsumers.Models;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;
using InpadStoreServer.UseCases.VentilationConsumers.Models;

namespace InpadStoreServer.UseCases.WarmSections.Models;

public class WarmSectionInfoModel
{
    public Guid Id { get; set; }
    public Guid WarmSubjectId { get; set; }
    public required string Name { get; set; }
    public int Floors { get; set; }
    public List<HotWaterSupplyConsumerModel> HotWaterSupplyConsumers { get; set; } = [];
    public List<HeatConsumerModel> HeatConsumers { get; set; } = [];
    public List<VentilationConsumerModel> VentilationConsumers { get; set; } = [];
}

public class WarmSectionInfoModelProfile : Profile
{
    public WarmSectionInfoModelProfile()
    {
        CreateMap<WarmSection, WarmSectionInfoModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid))
            .ForMember(x => x.WarmSubjectId, opt => opt.MapFrom(x => x.Subject.Uid));
    }
}