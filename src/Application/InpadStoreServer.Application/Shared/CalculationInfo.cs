using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Application.Shared;

public record CalculationInfo(List<SectionInfo> Section, double Sum, string SubjectName);

public record SectionInfo(string Name, List<InputInfo> Inputs, List<InputInfo> EmergencyInputs);

public record InputInfo(string Name, List<ConsumerInfo> Consumers, ResultInfo Result);

public record ResultInfo(
    string Name,
    double Cosj,
    double Tgj,
    double RatedPower,
    double ReactivePower,
    double FullPower,
    double MaxCurrent)
{
    public static ResultInfo Create(List<ConsumerInfo> consumers, string name)
    {
        var totalRatedPower = Math.Round(consumers.Sum(x => x.RatedPower), 2);
        var totalReactivePower = Math.Round(consumers.Sum(x => x.ReactivePower), 2);
        var totalFullPower = Math.Round(Math.Sqrt(totalRatedPower * totalRatedPower + totalReactivePower * totalReactivePower), 2);
        var totalMaxCurrent = Math.Round(totalFullPower / 0.66, 2);
        var totalCosj = Math.Round(totalRatedPower / totalFullPower, 2);
        var totalTgj = Math.Round(Math.Tan(Math.Acos(totalCosj)), 2);

        return new($"Вывод по {name}", totalCosj, totalTgj, totalRatedPower, totalReactivePower, totalFullPower, totalMaxCurrent);
    }
}

public class ConsumerInfo
{
    public string Name { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public double InstalledCapacityPerUnit { get; set; }
    public double InstalledCapacity { get; set; }
    public double CorrectionFactor { get; set; }
    public double DemandFactor { get; set; }
    public double MaxMismatchFactor { get; set; }
    public double Cosj { get; set; }
    public double Tgj { get; set; }
    public double RatedPower { get; set; }
    public double ReactivePower { get; set; }
    public double FullPower { get; set; }
    public double MaxCurrent { get; set; }
    public ConsumerType ConsumerType { get; set; }
}

public class CalculationInfoProfile : Profile
{
    public CalculationInfoProfile()
    {
        CreateMap<Consumer, ConsumerInfo>();
    }
}