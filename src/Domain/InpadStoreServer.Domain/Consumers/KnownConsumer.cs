using InpadStoreServer.Domain.Common;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Domain;

public class KnownConsumer : BaseEntity
{
    /// <summary>
    /// Название
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Установленная мощность на единицу
    /// </summary>
    public double InstalledCapacityPerUnit { get; set; }

    /// <summary>
    /// Кэф реактивной мощности
    /// </summary>
    public double Cosj { get; set; }
    
    /// <summary>
    /// Единицы измерения мощности
    /// </summary>
    public string PowerMeasureUnit { get; set; } = "кВт";
    
    /// <summary>
    /// Единицы измерения количества
    /// </summary>
    public required string QuantityMeasureUnit { get; set; }
    
    /// <summary>
    /// Тип потребителя
    /// </summary>
    public ConsumerType ConsumerType { get; set; }
    
    /// <summary>
    /// Группа по отношению к таблице 7.13
    /// </summary>
    public ConsumerGroup ConsumerGroup { get; set; }
    
    /// <summary>
    /// Категория потребителя
    /// </summary>
    public ConsumerCategory ConsumerCategory { get; set; }
    
    public int? SubjectId { get; set; }
    public virtual Subject? Subject { get; set; }
    
    public KnownConsumer(string name, double installedCapacityPerUnit, double cosj, string powerMeasureUnit, string quantityMeasureUnit)
    {
        Name = name;
        InstalledCapacityPerUnit = installedCapacityPerUnit;
        Cosj = cosj;
        PowerMeasureUnit = powerMeasureUnit;
        QuantityMeasureUnit = quantityMeasureUnit;
    }
    
    // Need empty .ctor for CsvReader 
    public KnownConsumer()
    {
        
    }
}