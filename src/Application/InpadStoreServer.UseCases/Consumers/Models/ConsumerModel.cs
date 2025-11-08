using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class ConsumerModel
{
    public Guid Id { get; set; }

    public Guid SectionId { get; set; }
    
    /// <summary>
    /// Название потребителя
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Пользовательское наименование
    /// </summary>
    public string? CustomName { get; set; }
    
    /// <summary>
    /// Количество
    /// </summary>
    public double Quantity { get; set; }
    
    /// <summary>
    /// Установленная мощность на единицу
    /// </summary>
    public double InstalledCapacityPerUnit { get; set; }

    public SectionModel? SectionModel { get; set; }
}

public class ConsumerModelProfile : Profile
{
    public ConsumerModelProfile()
    {
        CreateMap<Consumer, ConsumerModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(m => m.Uid))
            .ForMember(x => x.SectionId, opt => opt.MapFrom(x => x.Section.Uid));
    }
}