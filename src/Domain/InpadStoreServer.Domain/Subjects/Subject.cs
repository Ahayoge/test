using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Domain;

public class Subject : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Region { get; set; } = string.Empty;
    public double CorrectionFactor { get; set; }
    public double TotalArea { get; set; }
    public string Customer { get; set; } = string.Empty;
    
    public bool IsCalculated { get; set; }

    public string ReportPath { get; set; } = string.Empty;

    public Guid UserId { get; set; }
    public virtual User User { get; set; }

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
    
    public virtual ICollection<KnownConsumer> CustomConsumers { get; set; } = new List<KnownConsumer>();

    public void Calculate()
    {
        GroupBySections();
        IsCalculated = true;
    }
    
    private void GroupBySections()
    {
        foreach (var section in Sections)
        {
            section.GroupByInputs();
            section.GroupEmergencyInputs();
        }
    }
} 