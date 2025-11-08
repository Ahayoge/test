namespace InpadStoreServer.Services.Settings;

public class SwaggerSettings
{
    public const string SectionName = "Swagger";
    
    public bool Enabled { get; private set; } = false;

    public string OAuthClientId { get; private set; } = string.Empty;
    public string OAuthClientSecret { get; private set; } = string.Empty;
}