using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Domain.WarmAggregate;

public class WarmRegion : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public string State { get; set; } = string.Empty;
    
    public int Temperature { get; set; }
    
    public double Latitude { get; set; }
    
    public double Longitude { get; set; }
}