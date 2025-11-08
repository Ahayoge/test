using FluentAssertions;
using InpadStoreServer.Domain.Enums;
using License = InpadStoreServer.Domain.License;

namespace InpadStore.Domain.UnitTests;

public class LicenseTests
{
    [Fact]
    public void ExpiratedAt_Trail7Type_ShouldHasValidTime()
    {
        var licence = License.Create(LicenseType.Trial7);
        licence.ExpiredAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(7), TimeSpan.FromMinutes(1));
    }
    
    [Fact]
    public void IsValid_Trail7Type_ShoudBeTrue()
    {
        var licence = License.Create(LicenseType.Trial7);
        licence.IsValid().Should().BeTrue();
    }

    [Fact]
    public void Key_CreateNewLicense_ShoudNotEmpty()
    {
        var licence = License.Create(LicenseType.Trial7);
        licence.Key.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData(LicenseType.Trial7, true)]
    [InlineData(LicenseType.Trial14, false)]
    [InlineData(LicenseType.Month1, false)]
    [InlineData(LicenseType.Month3, false)]
    [InlineData(LicenseType.Month6, false)]
    [InlineData(LicenseType.Month12, false)]
    public void HasLimitedAccessTest(LicenseType licenseType, bool expected)
    {
        var licence = License.Create(licenseType);
        licence.HasLimitedAccess().Should().Be(expected);
    }

    [Fact]
    public void ExpiratedAt_UpdateLicenseTypeToTrial14_ShouldHasValidTime()
    {
        var licence = License.Create(LicenseType.Trial7);
        licence.Update(LicenseType.Trial14);
        
        licence.IsValid().Should().BeTrue();
        licence.ExpiredAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(14), TimeSpan.FromMinutes(1));
    }
}