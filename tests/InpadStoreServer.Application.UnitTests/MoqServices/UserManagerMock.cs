using InpadStoreServer.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace InpadStoreServer.Application.UnitTests.MoqServices;

public class UserManagerMock
{
    private static readonly IUserStore<User> Store = Substitute.For<IUserStore<User>>();
    private static readonly IPasswordHasher<User> PasswordHasher = Substitute.For<IPasswordHasher<User>>();
    private static readonly IOptions<IdentityOptions> IdentityOptions = Substitute.For<IOptions<IdentityOptions>>();
    
    public static UserManager<User> GetMockObject()
    {
        var userManagerMock =
            Substitute.For<UserManager<User>>(Store, IdentityOptions, PasswordHasher, null, null, null, null, null, null);

        return userManagerMock;
    }   
}