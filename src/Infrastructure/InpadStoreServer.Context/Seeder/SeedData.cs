using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Context.Seeder;

public static class SeedData
{
    public static User Admin => new()
    {
        Name = "Admin",
        Email = "admin@powerbuild.com",
        UserName = "admin@powerbuild.com",
        PasswordHash = "7459JTxTkNp%",
        Status = UserStatus.Active,
        EmailConfirmed = true,
    };

    public static User Test => new()
    {
        Name = "Test user",
        Email = "ilak8390@gmail.com",
        UserName = "ilak8390@gmail.com",
        PasswordHash = "12345",
        Status = UserStatus.Active,
        EmailConfirmed = true,
    };
}