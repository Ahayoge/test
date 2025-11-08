using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Domain;

public class Region : BaseEntity
{
    public string Name { get; set; }
    public double CorrectionFactor { get; set; }

    public string DisplayName { get; set; }

    public Region(string name, double correctionFactor, string displayName)
    {
        Name = name;
        CorrectionFactor = correctionFactor;
        DisplayName = displayName;
    }
}