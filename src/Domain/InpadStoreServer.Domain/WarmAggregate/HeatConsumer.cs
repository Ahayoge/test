using InpadStoreServer.Domain.Extensions;

namespace InpadStoreServer.Domain.WarmAggregate;

/// <summary>
/// Расчет на отопление
/// </summary>
public class HeatConsumer : WarmConsumer
{
    public int Floors { get; set; }
    
    public int T { get; set; }
    
    public double Area { get; set; }
    
    public int Bathrooms { get; set; }
    
    public override double QkW { get; set; }
    
    public override double QGcal { get; set; }
    
    public int WarmSectionId { get; set; }
    public virtual WarmSection WarmSection { get; set; }

    public override void Calculate()
    {
        var q = VentilationInterpolator.Interpolate(Floors, T);
        var heatkW = q * Area / 1000; // кВт тепла отопления
        var Q = 1.2 * 1.006 * (21 - T) * 25 / (3.6 * 1000); // тепловая назрузка одной ванны
        QkW = Math.Round(heatkW + Q * Bathrooms * Floors, 3); // тепло отопления + тепло 1 ванны * кол-во ванн
        QGcal = QkW.ToGcal();
    }
}