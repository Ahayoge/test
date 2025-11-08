using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.Application.Services;

public class UserService(UserManager<User> userManager, RoleManager<UserRole> roleManager) : IUserService
{
    public async Task AddRoleIfNotExists(User user, string role)
    {
        if ((await userManager.GetRolesAsync(user)).Any())
            return;
        
        if (await userManager.IsInRoleAsync(user, role))
            return;

        if (await roleManager.RoleExistsAsync(role) is false)
            return;
        
        await userManager.AddToRoleAsync(user, role).ConfigureAwait(false);
    }
}