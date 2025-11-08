using InpadStoreServer.Domain.Common;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Domain;

public class Consumer : BaseEntity, ICloneable<Consumer>
{
    /// <summary>
    /// Имя потребителя
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Пользовательское наименование
    /// </summary>
    public string? CustomName { get; set; }
    
    /// <summary>
    /// Количество
    /// </summary>
    public double Quantity { get; set; }
    
    /// <summary>
    /// Единица измерения
    /// </summary>
    public string MeasureUnit { get; set; }
    
    /// <summary>
    /// Установленная мощность на единицу
    /// </summary>
    public double InstalledCapacityPerUnit { get; set; }
    
    /// <summary>
    /// Установленная мощность
    /// </summary>
    public double InstalledCapacity { get; set; }
    
    /// <summary>
    /// Поправочный (региональный) кэф
    /// </summary>
    public double CorrectionFactor { get; set; }
    
    /// <summary>
    /// Кэф спроса
    /// </summary>
    public double DemandFactor { get; set; }
    
    /// <summary>
    /// Кэф несовпадения максимумов
    /// </summary>
    public double MaxMismatchFactor { get; set; }

    /// <summary>
    /// Кэф реактивной мощности
    /// </summary>
    public double Cosj { get; set; }
    
    /// <summary>
    /// Кэф реактивной мощности
    /// </summary>
    public double Tgj { get; set; }

    /// <summary>
    /// Номинальная мощность
    /// </summary>
    public double RatedPower { get; set; }

    /// <summary>
    /// Реактивная мощность
    /// </summary>
    public double ReactivePower { get; set; }

    /// <summary>
    /// Полная мощность
    /// </summary>
    public double FullPower { get; set; }
    
    /// <summary>
    /// Максимальный расчетный ток
    /// </summary>
    public double MaxCurrent { get; set; }

    public ConsumerType ConsumerType { get; set; }
    
    /// <summary>
    /// Группа по отношению к таблице 7.13
    /// </summary>
    public ConsumerGroup ConsumerGroup { get; set; }
    
    /// <summary>
    /// Категория потребителя
    /// </summary>
    public ConsumerCategory ConsumerCategory { get; set; }

    public int SectionId { get; set; }
    public virtual Section Section { get; set; }
    
    public Consumer() { }
    
    public Consumer(string name, string? customName, double quantity, double installedCapacityPerUnit, double cosj, string measureUnit, ConsumerType consumerType, ConsumerGroup consumerGroup, ConsumerCategory consumerCategory)
    {
        Name = name;
        CustomName = customName;
        Quantity = quantity;
        InstalledCapacityPerUnit = installedCapacityPerUnit;
        Cosj = cosj;
        MeasureUnit = measureUnit;
        InstalledCapacity = Math.Round(Quantity * InstalledCapacityPerUnit, 1, MidpointRounding.AwayFromZero);
        Tgj = Math.Round(Math.Tan(Math.Acos(Cosj)), 2);
        ConsumerType = consumerType;
        ConsumerGroup = consumerGroup;
        ConsumerCategory = consumerCategory;
    }

    public void AddQuantity(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentException("Quantity must be positive");
        }
        
        Quantity += quantity;
        InstalledCapacity = Math.Round(Quantity * InstalledCapacityPerUnit, 1, MidpointRounding.AwayFromZero);
    }

    public void CalculateFactors(Section section)
    {
        CorrectionFactor = ConsumerType is ConsumerType.Apartment ? section.Subject.CorrectionFactor : 1;
        InstalledCapacity = Math.Round(Quantity * InstalledCapacityPerUnit, 1, MidpointRounding.AwayFromZero);

        switch (ConsumerType)
        {
            case ConsumerType.Apartment:
                DemandFactor = Interpolator.InterpolateApartment((int)Quantity, GetApartmentType(), section.Subject.Region);
                return;
            case ConsumerType.Elevator:
                DemandFactor = Interpolator.InterpolateElevators((int)Quantity, section.Floors);
                return;
            case ConsumerType.Other:
            default:
                DemandFactor = 1;
                return;
        }
    }

    private ApartmentType GetApartmentType()
    {
        return InstalledCapacityPerUnit switch
        {
            > 10 => ApartmentType.HighComfort,
            < 10 => ApartmentType.LowComfort,
            _ => ApartmentType.Comfort
        };
    }

    public void CalculateAdditionalPowerFactors()
    {
        if (ConsumerType is ConsumerType.Apartment && (int)InstalledCapacityPerUnit == 10)
            RatedPower = Math.Round(Quantity * CorrectionFactor * DemandFactor * MaxMismatchFactor, 2);
        else
            RatedPower = Math.Round(InstalledCapacity * CorrectionFactor * DemandFactor * MaxMismatchFactor, 2);

        Tgj = Math.Round(Math.Tan(Math.Acos(Cosj)), 2);
        ReactivePower = Math.Round(Tgj * RatedPower, 2);
        FullPower = Math.Round(RatedPower / Cosj, 2);
        MaxCurrent = Math.Round(FullPower / 0.66, 2);
    }

    public Consumer Chunk(double quantity)
    {
        return new Consumer(
            Name,
            CustomName,
            quantity,
            InstalledCapacityPerUnit,
            Cosj,
            MeasureUnit,
            ConsumerType,
            ConsumerGroup,
            ConsumerCategory)
        {
            Uid = Uid,
            MaxMismatchFactor = MaxMismatchFactor
        };
    }

    public Consumer Clone() => (Consumer)MemberwiseClone();

    public Consumer CloneWithoutId()
    {
        return new Consumer(
            Name,
            CustomName,
            Quantity,
            InstalledCapacityPerUnit,
            Cosj,
            MeasureUnit,
            ConsumerType,
            ConsumerGroup,
            ConsumerCategory);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj))
            return false;

        if (ReferenceEquals(this, obj))
            return true;
        
        return obj is Consumer consumer && consumer.Uid == Uid;
    }

    public override int GetHashCode() => Uid.GetHashCode();
}