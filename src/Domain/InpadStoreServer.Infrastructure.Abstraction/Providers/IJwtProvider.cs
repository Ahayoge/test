using InpadStoreServer.Domain;

namespace InpadStoreServer.Infrastructure.Abstraction.Providers;

public interface IJwtProvider
{
    Task<string> GenerateAccessToken(User user);
    string GenerateRefreshToken();
}