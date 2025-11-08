using FluentAssertions;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStore.Domain.UnitTests;

public class VentilationInterpolatorTests
{
    [Theory]
    [InlineData(1, -1, 47)]
    [InlineData(1, -5, 47)]
    [InlineData(1, -7, 47.4)]
    [InlineData(2, -10, 48)]
    [InlineData(2, -14, 48.8)]
    [InlineData(3, -15, 49)]
    [InlineData(3, -20, 51)]
    [InlineData(2, -22, 52.6)]
    [InlineData(1, -25, 55)]
    [InlineData(2, -30, 59)]
    [InlineData(2, -35, 64)]
    [InlineData(3, -40, 67)]
    [InlineData(2, -45, 71)]
    [InlineData(2, -48, 72.2)]
    [InlineData(1, -50, 73)]
    [InlineData(1, -51, 73.2)]
    [InlineData(3, -55, 74)]
    [InlineData(3, -65, 74)]
    public void Interpolate_FloorsBetween1And3(int floors, int temperature, double excepted)
    {
        var actual = VentilationInterpolator.Interpolate(floors, temperature);
        actual.Should().Be(excepted);
    }
    
     [Theory]
     [InlineData(4, -2, 37)]
     [InlineData(4, -5, 37)]
     [InlineData(4, -10, 38)]
     [InlineData(5, -15, 40)]
     [InlineData(5, -19, 41.6)]
     [InlineData(4, -20, 42)]
     [InlineData(6, -25, 45)]
     [InlineData(5, -30, 49)]
     [InlineData(5, -33, 52.6)]
     [InlineData(4, -35, 55)]
     [InlineData(5, -40, 59)]
     [InlineData(6, -45, 64)]
     [InlineData(4, -50, 66)]
     [InlineData(4, -51, 66.6)]
     [InlineData(4, -55, 69)]
     [InlineData(4, -70, 69)]
     public void Interpolate_FloorsBetween4And6(int floors, int temperature, double excepted)
     {
         var actual = VentilationInterpolator.Interpolate(floors, temperature);
         actual.Should().Be(excepted);
     }
     
     [Theory]
     [InlineData(7, -3, 34)]
     [InlineData(8, -5, 34)]
     [InlineData(8, -8, 34.6)]
     [InlineData(7, -10, 35)]
     [InlineData(8, -15, 36)]
     [InlineData(9, -20, 37)]
     [InlineData(9, -25, 40)]
     [InlineData(9, -27, 40.8)]
     [InlineData(10, -30, 42)]
     [InlineData(8, -35, 48)]
     [InlineData(7, -40, 52)]
     [InlineData(7, -44, 55.2)]
     [InlineData(9, -45, 56)]
     [InlineData(10, -50, 59)]
     [InlineData(8, -55, 62)]
     [InlineData(9, -75, 62)]
     public void Interpolate_FloorsBetween7And10(int floors, int temperature, double excepted)
     {
         var actual = VentilationInterpolator.Interpolate(floors, temperature);
         actual.Should().Be(excepted);
     }
     
     [Theory]
     [InlineData(11, -3, 31)]
     [InlineData(13, -5, 31)]
     [InlineData(11, -10, 32)]
     [InlineData(11, -13, 32.6)]
     [InlineData(12, -15, 33)]
     [InlineData(14, -20, 35)]
     [InlineData(13, -25, 37)]
     [InlineData(13, -26, 37.8)]
     [InlineData(11, -30, 41)]
     [InlineData(12, -35, 45)]
     [InlineData(14, -40, 49)]
     [InlineData(12, -45, 52)]
     [InlineData(13, -50, 55)]
     [InlineData(13, -54, 56.6)]
     [InlineData(14, -55, 57)]
     [InlineData(11, -75, 57)]
     public void Interpolate_FloorsBetween11And14(int floors, int temperature, double excepted)
     {
         var actual = VentilationInterpolator.Interpolate(floors, temperature);
         actual.Should().Be(excepted);
     }
     
     [Theory]
     [InlineData(16, -3, 30)]
     [InlineData(20, -5, 30)]
     [InlineData(22, -10, 31)]
     [InlineData(22, -12, 31.4)]
     [InlineData(24, -15, 32)]
     [InlineData(17, -20, 33)]
     [InlineData(28, -25, 36)]
     [InlineData(28, -28, 38.4)]
     [InlineData(16, -30, 40)]
     [InlineData(15, -35, 43)]
     [InlineData(18, -40, 47)]
     [InlineData(23, -45, 50)]
     [InlineData(23, -49, 51.6)]
     [InlineData(24, -50, 52)]
     [InlineData(39, -55, 55)]
     [InlineData(40, -75, 55)]
     public void Interpolate_FloorsMore15(int floors, int temperature, double excepted)
     {
         var actual = VentilationInterpolator.Interpolate(floors, temperature);
         actual.Should().Be(excepted);
     }
}