namespace InpadStoreServer.Domain.Extensions;

public static class MathExtensions
{
    public static bool IsPercentageDifferenceLessOrEqual(double first, double second, double percent = 15)
    {
        var difference = Math.Abs(first - second);
        var maxNumber = Math.Max(first, second);
        var percentageDifference = difference / maxNumber * 100;
        if (double.IsNaN(percentageDifference))
            return false;
        return percentageDifference <= percent;
    }
}