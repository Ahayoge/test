namespace InpadStoreServer.Services.Settings;

public class MainSettings
{
    public const string SectionName = "Main";
    
    public string PublicUrl { get; private set; } = string.Empty;
    public string InternalUrl { get; private set; } = string.Empty;
    public string AllowedOrigins { get; private set; } = string.Empty;
    public int UploadFileSizeLimit { get; private set; } = 20971520;
    public int UploadAvatarSizeLimit { get; private set; }
}