namespace InpadStoreServer.Domain.WarmAggregate;

/// <summary>
/// СП 124.13330.2012 Приложение В
/// </summary>
public static class VentilationInterpolator
{
    
    /// <summary>
    /// 2-3 этажные одноквартирные облокированные
    /// </summary>
    private static readonly Dictionary<int, int> T1 = new()
    {
        {-5, 47},
        {-10, 48},
        {-15, 49},
        {-20, 51},
        {-25, 55},
        {-30, 59},
        {-35, 64},
        {-40, 67},
        {-45, 71},
        {-50, 73},
        {-55, 74}
    };
    
    /// <summary>
    /// 4-6 этажные
    /// </summary>
    private static readonly Dictionary<int, int> T2 = new()
    {
        {-5, 37},
        {-10, 38},
        {-15, 40},
        {-20, 42},
        {-25, 45},
        {-30, 49},
        {-35, 55},
        {-40, 59},
        {-45, 64},
        {-50, 66},
        {-55, 69}
    };
    
    /// <summary>
    /// 7-10 этажные
    /// </summary>
    private static readonly Dictionary<int, int> T3 = new()
    {
        {-5, 34},
        {-10, 35},
        {-15, 36},
        {-20, 37},
        {-25, 40},
        {-30, 42},
        {-35, 48},
        {-40, 52},
        {-45, 56},
        {-50, 59},
        {-55, 62}
    };
    
    /// <summary>
    /// 11-14 этажные
    /// </summary>
    private static readonly Dictionary<int, int> T4 = new()
    {
        {-5, 31},
        {-10, 32},
        {-15, 33},
        {-20, 35},
        {-25, 37},
        {-30, 41},
        {-35, 45},
        {-40, 49},
        {-45, 52},
        {-50, 55},
        {-55, 57}
    };
    
    /// <summary>
    /// Более 15 этажей
    /// </summary>
    private static readonly Dictionary<int, int> T5 = new()
    {
        {-5, 30},
        {-10, 31},
        {-15, 32},
        {-20, 33},
        {-25, 36},
        {-30, 40},
        {-35, 43},
        {-40, 47},
        {-45, 50},
        {-50, 52},
        {-55, 55}
    };

    public static double Interpolate(int floors, int temperature)
    {
        const int min = -5;
        const int max = -55;
        
        var temperatures = GetInterpolatingTableByFloors(floors);
        if (temperatures.TryGetValue(temperature, out var value))
            return value;
       
        if (temperature < max)
            return temperatures[max];

        if (temperature > min)
            return temperatures[min];
        
        var (x1, x2) = GetInterpolationInterval(temperature, temperatures);
        var fx1 = temperatures[x1];
        var fx2 = temperatures[x2];
        return Math.Round(Interpolator.Interpolate(x1, x2, fx1, fx2, temperature), 3);
    }

    private static Dictionary<int, int> GetInterpolatingTableByFloors(int floors) => floors switch
    {
        <= 3 => T1,
        <= 6 => T2,
        <= 10 => T3,
        <= 14 => T4,
        _ => T5
    };

    private static (int, int) GetInterpolationInterval(int qty, Dictionary<int, int> interpolationTable)
    {
        var intervals = interpolationTable.Keys.ToList();

        var max = intervals.First(x => x < qty);
        var index = intervals.IndexOf(max) - 1;
        
        if (index < 0)
            index = 0;
        
        var min = intervals[index];
        return (min, max);
    }
}