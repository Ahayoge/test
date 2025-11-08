using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Domain.WarmAggregate;

public abstract class WarmConsumer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public string CustomName { get; set; } = string.Empty;
    
    public abstract double QkW { get; set; }
    
    public abstract double QGcal { get; set; }

    public abstract void Calculate();
}