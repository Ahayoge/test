using InpadStoreServer.Domain;

namespace InpadStoreServer.Infrastructure.Abstraction.Services;

public interface IUserService
{
    Task AddRoleIfNotExists(User user, string role);
}