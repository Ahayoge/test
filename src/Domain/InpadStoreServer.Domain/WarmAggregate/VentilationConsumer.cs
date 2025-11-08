using InpadStoreServer.Domain.Extensions;

namespace InpadStoreServer.Domain.WarmAggregate;

/// <summary>
/// Расчет тепла на вентиляцию
/// </summary>
public class VentilationConsumer : WarmConsumer
{
    /// <summary>
    /// Температура внутреннего воздуха
    /// </summary>
    public int To { get; set; }
    
    /// <summary>
    /// Температура наружнего воздуха
    /// </summary>
    public int Ti { get; set; }
    
    /// <summary>
    /// Расход воздуха
    /// </summary>
    public double Q { get; set; }
    
    /// <summary>
    /// Расхож тепла в кВт
    /// </summary>
    public override double QkW { get; set; }
    
    /// <summary>
    /// Расход тепла 
    /// </summary>
    public override double QGcal { get; set; }
    
    public int WarmSectionId { get; set; }
    public virtual WarmSection WarmSection { get; set; }

    public override void Calculate()
    {
        QkW = Math.Round(1.2 * 1.006 * (Ti - To) * Q / (3.6 * 1000), 3);
        QGcal = QkW.ToGcal();
    }
}