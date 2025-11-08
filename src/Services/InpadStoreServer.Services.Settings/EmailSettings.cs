namespace InpadStoreServer.Services.Settings;

public class EmailSettings
{
    public const string SectionName = "EmailConfiguration";

    public string From { get; private set; } = string.Empty;
    public string SmtpServer { get; private set; } = string.Empty;
    public bool EnableSsl { get; private set; }
    public int Port { get; private set; }
    public string UserName { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
}