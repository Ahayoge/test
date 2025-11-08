
namespace InpadStoreServer.Context.Settings;

public class DbSettings
{
    public const string SectionName = "Database";
    public DbType Type { get; private set; }
    public string ConnectionString { get; private set; } = string.Empty;
    public DbInitSettings? Init { get; private set; }
}

public class DbInitSettings
{
    public bool AddDemoData { get; private set; }

    public bool AddAdministrator { get; private set; }
    public UserCredentials? Administrator { get; private set; }
}

public class UserCredentials
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
}