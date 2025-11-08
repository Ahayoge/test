using InpadStoreServer.Domain.Enums;
using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.Domain;

public class User : IdentityUser<Guid>
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public UserStatus Status { get; set; }
    public string? RefreshToken { get; private set; }
    public DateTime RefreshTokenExpiryTime { get; private set; }

    public int? LicenseId { get; set; }
    public virtual License? License { get; set; }
    
    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    
    public virtual ICollection<WarmSubject> WarmSubjects { get; set; } = new List<WarmSubject>();

    public bool HasValidRefreshToken(string refreshToken)
    {
        return !string.IsNullOrWhiteSpace(RefreshToken) && refreshToken == RefreshToken && RefreshTokenExpiryTime >= DateTime.Now;
    }

    public void UpdateRefreshToken(string refreshToken, DateTime refreshTokenExpiryTime)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new ArgumentNullException(nameof(refreshToken));

        ArgumentOutOfRangeException.ThrowIfLessThan(refreshTokenExpiryTime, DateTime.Now);

        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = refreshTokenExpiryTime;
    }

    public void ResetRefreshToken()
    {
        RefreshToken = string.Empty;
        RefreshTokenExpiryTime = DateTime.MinValue;
    }
    
    public void Update(string email, string name, string? surname)
    {
        if (email.ToLower() != Email?.ToLower())
            ChangeEmail(email);
        Name = name;
        Surname = surname;
    }

    private void ChangeEmail(string newEmail)
    {
        Email = UserName = newEmail;
        NormalizedEmail = NormalizedUserName = newEmail.ToUpper();
    }

    public void CreateOrUpdateLicense(LicenseType licenseType)
    {
        if (License is not null)
            License.Update(licenseType);
        else
            License = License.Create(licenseType);
    }

    public void RemoveLicense()
    {
        LicenseId = null;
        License = null;
    }
}