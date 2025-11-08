using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Consumers.Models;

public class ConsumerInfoModel
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Название потребителя
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Количество
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Установленная мощность на единицу
    /// </summary>
    public double InstalledCapacityPerUnit { get; set; }

    public SectionModel? SectionModel { get; set; }
}