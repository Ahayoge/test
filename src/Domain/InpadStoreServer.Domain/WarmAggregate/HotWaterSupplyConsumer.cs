using InpadStoreServer.Domain.Extensions;

namespace InpadStoreServer.Domain.WarmAggregate;

/// <summary>
/// Расчет тепла на ГВС
/// </summary>
public class HotWaterSupplyConsumer : WarmConsumer
{
    /// <summary>
    /// Температура горячей воды
    /// </summary>
    public int Th { get; set; }
    
    /// <summary>
    /// Температура холодной воды
    /// </summary>
    public int Tc { get; set; }
    
    /// <summary>
    /// Максимальный часовой расход
    /// </summary>
    public double QHour { get; set; }

    /// <summary>
    /// Расход тепла в кВт
    /// </summary>
    public override double QkW { get; set; }
    
    /// <summary>
    /// Расход тепла в Гкал
    /// </summary>
    public override double QGcal { get; set; }
    
    /// <summary>
    /// Расход тепла в кВт с запасом
    /// </summary>
    public double QkWWithReserve { get; set; }
    
    /// <summary>
    /// Расход тепла в Гкал с запасом
    /// </summary>
    public double QGcalWithReserve { get; set; }
    
    public int WarmSectionId { get; set; }
    public virtual WarmSection WarmSection { get; set; }

    public override void Calculate()
    {
        QkW = Math.Round(1.16 * (Th - Tc) * QHour, 3);
        QkWWithReserve = 1.1 * QkW;
        QGcal = QkW.ToGcal();
        QGcalWithReserve = 1.1 * QGcal;
    }
}