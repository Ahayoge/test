using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Domain.WarmAggregate;

public class WarmSection : BaseEntity
{
    /// <summary>
    /// Название секции
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Кол-во этажей
    /// </summary>
    public int Floors { get; set; }
    
    public int SubjectId { get; set; }
    public virtual WarmSubject Subject { get; set; }
    
    public virtual ICollection<HeatConsumer> HeatConsumers { get; set; } = new List<HeatConsumer>();
    
    public virtual ICollection<VentilationConsumer> VentilationConsumers { get; set; } = new List<VentilationConsumer>();
    
    public virtual ICollection<HotWaterSupplyConsumer> HotWaterSupplyConsumers { get; set; } = new List<HotWaterSupplyConsumer>();

    public void Update(HotWaterSupplyConsumer consumer)
    {
        if (HotWaterSupplyConsumers.Contains(consumer) is false)
            consumer.WarmSectionId = Id;
        consumer.Calculate();
    }
    
    public void Update(HeatConsumer consumer)
    {
        if (HeatConsumers.Contains(consumer) is false)
            consumer.WarmSectionId = Id;
        consumer.Calculate();
    }
    
    public void Update(VentilationConsumer consumer)
    {
        if (VentilationConsumers.Contains(consumer) is false)
            consumer.WarmSectionId = Id;
        consumer.Calculate();
    }
}