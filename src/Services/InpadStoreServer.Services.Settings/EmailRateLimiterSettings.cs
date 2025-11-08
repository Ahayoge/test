namespace InpadStoreServer.Services.Settings;

public class EmailRateLimiterSettings
{
    public const string SectionName = "EmailRateLimiter";
    
    public int PermitLimit { get; set; }
    
    public double Window { get; set; }
}