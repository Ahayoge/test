using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Auth.Queries.Refresh;

public sealed record RefreshTokenQuery(string RefreshToken, string UserId) : IQuery<AuthModel>;