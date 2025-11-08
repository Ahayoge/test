namespace InpadStoreServer.Domain.Extensions;

public static class DoubleExtensions
{
    public static double ToGcal(this double value)
    {
        return Math.Round(value / (1000 * 1.163), 3);
    }
}