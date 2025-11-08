using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Domain;

/// <summary>
/// Read more https://sopromat.xyz/calculators?name=interpolation_linear
/// </summary>
public static class Interpolator
{
    
    /// <summary>
    /// Таблица 7.4 - Коэффициенты спроса для лифтовых установок до 12 этажей
    /// </summary>
    private static readonly Dictionary<int, double> LowRiseBuilding = new()
    {
        {1, 1},
        {2, 0.8},
        {3, 0.8},
        {4, 0.7},
        {5, 0.7},
        {6, 0.65},
        {10, 0.5},
        {20, 0.4},
        {25, 0.35},
    };
    
    /// <summary>
    /// Таблица 7.4 - Коэффициенты спроса для лифтовых установок свыше 12 этажей
    /// </summary>
    private static readonly Dictionary<int, double> HighRiseBuilding = new()
    {
        {1, 1},
        {2, 0.9},
        {3, 0.9},
        {4, 0.8},
        {5, 0.8},
        {6, 0.75},
        {10, 0.6},
        {20, 0.5},
        {25, 0.4},
    };
    
    /// <summary>
    /// Таблица 7.1 - Удельная расчетная электрическая нагрузка электроприемников квартир жилых зданий
    /// </summary>
    private static readonly Dictionary<int, double> ComfortApartmentTable = new()
    {
        {1, 10},
        {5, 10},
        {6, 5.1},
        {9, 3.8},
        {12, 3.2},
        {15, 2.8},
        {18, 2.6},
        {24, 2.2},
        {40, 1.95},
        {60, 1.7},
        {100, 1.5},
        {200, 1.36},
        {400, 1.27},
        {600, 1.23},
        {1000, 1.19},
    };

    /// <summary>
    /// Таблица 7.1а - Удельная расчетная электрическая нагрузка электроприемников квартир жилых зданий для городской агломерации "г.Москва - Московская область
    /// </summary>
    private static readonly Dictionary<int, double> ComfortApartmentTableForMoscowRegions = new()
    {
        { 1, 10 },
        { 5, 10 },
        { 6, 4.13 },
        { 9, 3.08 },
        { 12, 2.6 },
        { 15, 2.27 },
        { 18, 2.11 },
        { 24, 1.78 },
        { 40, 1.45 },
        { 60, 1.16 },
        { 100, 0.97 },
        { 200, 0.91 },
        { 400, 0.79 },
        { 600, 0.67 },
        { 1000, 0.63 },
        { 1500, 0.61 },
        { 2000, 0.59 },
    };
    
    /// <summary>
    /// Таблица 7.3 - Коэффициенты одновременности для квартир повышенной комфортности
    /// </summary>
    private static readonly Dictionary<int, double> HighComfortApartmentTable = new()
    {
        {1, 1},
        {5, 1},
        {6, 0.51},
        {9, 0.38},
        {12, 0.32},
        {15, 0.29},
        {18, 0.26},
        {24, 0.24},
        {40, 0.2},
        {60, 0.18},
        {100, 0.16},
        {200, 0.14},
        {400, 0.13},
        {600, 0.11},
    };
    
    public static double Interpolate(int x1, int x2, double fx1, double fx2, int x)
        => fx1 + (x - x1) * ((fx2 - fx1) / (x2 - x1));

    public static double InterpolateApartment(int qty, ApartmentType type, string region) =>
        type switch
        {
            ApartmentType.HighComfort => Interpolate(qty, true, 1, region),
            ApartmentType.Comfort => Interpolate(qty, false, 1, region),
            _ => Interpolate(qty, false, 10, region),
        };

    private static double Interpolate(int qty, bool isHighComfortApartment, int demand, string region)
    {
        const int maxCountForLowComfort = 1000;
        const int maxCountForHighComfort = 600;
        var dictionary = GetApartmentTableByRegion(region, isHighComfortApartment);
        var max = isHighComfortApartment ? maxCountForHighComfort : maxCountForLowComfort;
        
        if (dictionary.TryGetValue(qty, out var value))
            return Math.Round(value / demand, 3, MidpointRounding.AwayFromZero);

        if (qty > max)
            return Math.Round(dictionary[max] / demand, 3, MidpointRounding.AwayFromZero);

        var (x1, x2) = GetInterpolationInterval(qty, dictionary);

        var fx1 = dictionary[x1];
        var fx2 = dictionary[x2];
        return Math.Round(Interpolate(x1, x2, fx1, fx2, qty) / demand, 3, MidpointRounding.AwayFromZero);
    }

    private static Dictionary<int, double> GetApartmentTableByRegion(string region, bool isHighComfortApartment)
    {
        const string moscowRegion = "г.Москва. Московская область";
        if (string.Equals(moscowRegion, region, StringComparison.CurrentCultureIgnoreCase))
            return isHighComfortApartment ? HighComfortApartmentTable : ComfortApartmentTableForMoscowRegions;
        return isHighComfortApartment ? HighComfortApartmentTable : ComfortApartmentTable;
    }

    public static double InterpolateElevators(int qty, int floors) => Interpolate(qty, floors >= 12);

    private static double Interpolate(int qty, bool isHighRiseBuilding)
    {
        const int min = 1;
        const int max = 25;
        var building = isHighRiseBuilding ? HighRiseBuilding : LowRiseBuilding;
        
        if (building.TryGetValue(qty, out var value))
            return value;

        if (qty > max)
            return building[max];

        if (qty < min)
            return building[min];

        var (x1, x2) = GetInterpolationInterval(qty, building);

        var fx1 = building[x1];
        var fx2 = building[x2];
        return Math.Round(Interpolate(x1, x2, fx1, fx2, qty), 3);
    }

    private static (int, int) GetInterpolationInterval(int qty, Dictionary<int, double> interpolationTable)
    {
        var intervals = interpolationTable.Keys.ToList();

        var max = intervals.MaxBy(x => x > qty);
        var index = intervals.IndexOf(max) - 1;
        
        if (index < 0)
            index = 0;
        
        var min = intervals[index];
        return (min, max);
    }
}