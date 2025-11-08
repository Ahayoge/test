namespace InpadStoreServer.Services.Settings;

public class IdentitySettings
{
    public const string SectionName = "Identity";
    
    public string Url { get; private set; } = string.Empty;
}
