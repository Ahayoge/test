using FluentAssertions;
using InpadStoreServer.Domain.Extensions;

namespace InpadStore.Domain.UnitTests;

public class MathExtensionsTests
{
    [Theory]
    [InlineData(100, 100, true)]
    [InlineData(100, 85, true)]
    [InlineData(100, 90, true)]
    [InlineData(100, 85.1, true)]
    [InlineData(0, 0, false)]
    [InlineData(100, 80, false)]
    [InlineData(100, 84.9, false)]
    [InlineData(100, 50, false)]
    [InlineData(100, 40, false)]
    [InlineData(100, 10, false)]
    public static void IsDifferenceBetweenTwoDigitsLessOrEqual_ShouldReturnExceptedValue(double first, double second, bool expected)
    {
        var actual = MathExtensions.IsPercentageDifferenceLessOrEqual(first, second);
        actual.Should().Be(expected);
    }
}