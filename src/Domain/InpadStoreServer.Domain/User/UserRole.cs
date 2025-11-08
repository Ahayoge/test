using InpadStoreServer.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.Domain;

public class UserRole : IdentityRole<Guid>
{
    public static UserRole Admin => new(nameof(Role.Admin));
    
    public static UserRole Manager => new(nameof(Role.Manager));
    
    public static UserRole User => new(nameof(Role.User));
    
    public UserRole() { }

    public UserRole(string roleName) : base(roleName) { }
}