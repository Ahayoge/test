namespace InpadStoreServer.Services.Settings;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenExpiryDurationDays { get; set; }
    public int RefreshTokenExpiryDurationDays { get; set; }
}