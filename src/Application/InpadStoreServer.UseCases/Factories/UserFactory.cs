using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Factories;

public static class UserFactory
{
    public static User Create(RegisterUserModel model)
    {
        return new User
        {
            Name = model.Name,
            Email = model.Email,
            UserName = model.Email,
            Status = UserStatus.Active,
            PasswordHash = model.Password,
            EmailConfirmed = false,
        };
    }
}