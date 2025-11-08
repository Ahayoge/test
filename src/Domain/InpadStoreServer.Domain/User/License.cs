using InpadStoreServer.Domain.Common;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Domain;

public class License : BaseEntity
{
    public Guid Key { get; private set; }
    public LicenseType LicenseType { get; private set; }
    public LicenseStatus LicenseStatus { get; private set; }
    public DateTime ExpiredAt { get; private set; }
    
    public Guid UserId { get; private set; }
    public virtual User User { get; private set; }

    public void Update(LicenseType licenseType)
    {
        Key = Guid.NewGuid();
        LicenseType = licenseType;
        LicenseStatus = LicenseStatus.Valid;
        ExpiredAt = MapLicenseTypeToDateTime(licenseType);
    }

    private DateTime MapLicenseTypeToDateTime(LicenseType licenseType) => licenseType switch
    {
        LicenseType.Trial7 => DateTime.UtcNow.AddDays(7),
        LicenseType.Trial14 => DateTime.UtcNow.AddDays(14),
        LicenseType.Month1 => DateTime.Now.AddMonths(1),
        LicenseType.Month3 => DateTime.Now.AddMonths(3),
        LicenseType.Month6 => DateTime.Now.AddMonths(6),
        LicenseType.Month12 => DateTime.Now.AddYears(1),
        _ => throw new ArgumentOutOfRangeException(nameof(licenseType))
    };

    public bool IsValid()
    {
        return Key != Guid.Empty && LicenseStatus is LicenseStatus.Valid && ExpiredAt >= DateTime.UtcNow;
    }

    public bool HasLimitedAccess()
    {
        return IsValid() && LicenseType is LicenseType.Trial7;
    }

    public static License Create(LicenseType licenseType)
    {
        var license = new License();
        license.Update(licenseType);
        return license;
    }
}