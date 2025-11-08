using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Domain.WarmAggregate;

public class WarmSubject : BaseEntity
{
    /// <summary>
    /// Название объекта
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Заказчик
    /// </summary>
    public string Customer { get; set; } = string.Empty;
    
    /// <summary>
    /// Регион
    /// </summary>
    public string Region { get; set; } = string.Empty;
    
    /// <summary>
    /// Температура региона 
    /// </summary>
    public int Temperature { get; set; }
    
    /// <summary>
    /// Общая площадь
    /// </summary>
    public double TotalArea { get; set; }
    
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
    
    public virtual ICollection<WarmSection> Sections { get; set; } = new List<WarmSection>();
}