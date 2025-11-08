namespace InpadStoreServer.Services.Settings;

public class RabbitMqSettings
{
    public const string SectionName = "RabbitMq";
    
    public string Uri { get; private set; } = string.Empty;
    public string UserName { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
}
