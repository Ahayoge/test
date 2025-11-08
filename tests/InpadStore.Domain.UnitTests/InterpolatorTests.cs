using FluentAssertions;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStore.Domain.UnitTests;

public class InterpolatorTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 0.8)]
    [InlineData(3, 0.8)]
    [InlineData(4, 0.7)]
    [InlineData(5, 0.7)]
    [InlineData(6, 0.65)]
    [InlineData(8, 0.575)]
    [InlineData(10, 0.5)]
    [InlineData(14, 0.46)]
    [InlineData(20, 0.4)]
    [InlineData(24, 0.36)]
    [InlineData(25, 0.35)]
    [InlineData(100, 0.35)]
    public void InterpolateElevators_LowRiseBuildingTest(int qty, double expectedValue)
    {
        const int lowRiseBuildingFloorsCount = 10;
        var result = Interpolator.InterpolateElevators(qty, lowRiseBuildingFloorsCount);

        result.Should().Be(expectedValue);
    }
    
    
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 0.9)]
    [InlineData(3, 0.9)]
    [InlineData(4, 0.8)]
    [InlineData(5, 0.8)]
    [InlineData(6, 0.75)]
    [InlineData(9, 0.638)]
    [InlineData(10, 0.6)]
    [InlineData(17, 0.53)]
    [InlineData(20, 0.5)]
    [InlineData(23, 0.44)]
    [InlineData(25, 0.4)]
    [InlineData(100, 0.4)]
    public void InterpolateElevators_HighRiseBuildingTest(int qty, double expectedValue)
    {
        const int highRiseBuildingFloorsCount = 24;
        var result = Interpolator.InterpolateElevators(qty, highRiseBuildingFloorsCount);

        result.Should().Be(expectedValue);
    }
    
    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 10)]
    [InlineData(3, 10)]
    [InlineData(4, 10)]
    [InlineData(5, 10)]
    [InlineData(6, 5.1)]
    [InlineData(9, 3.8)]
    [InlineData(12, 3.2)]
    [InlineData(15, 2.8)]
    [InlineData(18, 2.6)]
    [InlineData(24, 2.2)]
    [InlineData(40, 1.95)]
    [InlineData(51, 1.813)]
    [InlineData(60, 1.7)]
    [InlineData(76, 1.62)]
    [InlineData(100, 1.5)]
    [InlineData(130, 1.458)]
    [InlineData(200, 1.36)]
    [InlineData(400, 1.27)]
    [InlineData(600, 1.23)]
    [InlineData(1000, 1.19)]
    public void InterpolateApartment_ComfortApartmentTest(int qty, double expectedValue)
    {
        var result = Interpolator.InterpolateApartment(qty, ApartmentType.Comfort, "testRegion");

        result.Should().Be(expectedValue);
    }
    
    [Theory]
    [InlineData(1, 1)]
    [InlineData(6, 0.51)]
    [InlineData(18, 0.26)]
    [InlineData(24, 0.22)]
    [InlineData(40, 0.195)]
    [InlineData(60, 0.17)]
    [InlineData(76, 0.162)]
    [InlineData(100, 0.15)]
    [InlineData(130, 0.146)]
    [InlineData(200, 0.136)]
    [InlineData(400, 0.127)]
    [InlineData(600, 0.123)]
    [InlineData(1000, 0.119)]
    public void InterpolateApartment_LowComfortApartmentTest(int qty, double expectedValue)
    {
        var result = Interpolator.InterpolateApartment(qty, ApartmentType.LowComfort, "testRegion");

        result.Should().Be(expectedValue);
    }
    
    [Theory]
    [InlineData(1, 1)]
    [InlineData(6, 0.51)]
    [InlineData(9, 0.38)]
    [InlineData(12, 0.32)]
    [InlineData(15, 0.29)]
    [InlineData(18, 0.26)]
    [InlineData(24, 0.24)]
    [InlineData(40, 0.2)]
    [InlineData(60, 0.18)]
    [InlineData(76, 0.172)]
    [InlineData(100, 0.16)]
    [InlineData(132, 0.154)]
    [InlineData(200, 0.14)]
    [InlineData(400, 0.13)]
    [InlineData(600, 0.11)]
    [InlineData(1000, 0.11)]
    public void InterpolateApartment_HighComfortApartmentTest(int qty, double expectedValue)
    {
        var result = Interpolator.InterpolateApartment(qty, ApartmentType.HighComfort, "testRegion");
        result.Should().Be(expectedValue);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(6, 4.13)]
    [InlineData(9, 3.08)]
    [InlineData(12, 2.6)]
    [InlineData(15, 2.27)]
    [InlineData(18, 2.11)]
    [InlineData(24, 1.78)]
    [InlineData(40, 1.45)]
    [InlineData(60, 1.16)]
    [InlineData(76, 1.084)]
    [InlineData(100, 0.97)]
    [InlineData(132, 0.951)]
    [InlineData(200, 0.91)]
    [InlineData(400, 0.79)]
    [InlineData(600, 0.67)]
    [InlineData(1000, 0.63)]
    [InlineData(1500, 0.61)]
    [InlineData(2000, 0.59)]
    public void InterpolateApartmentForMoscowRegions_ComfortApartmentTest(int qty, double expectedValue)
    {
        var result = Interpolator.InterpolateApartment(qty, ApartmentType.Comfort, "г.Москва. Московская область");
        result.Should().Be(expectedValue);
    }
}