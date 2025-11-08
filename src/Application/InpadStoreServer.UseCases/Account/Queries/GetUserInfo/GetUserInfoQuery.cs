using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;

namespace InpadStoreServer.UseCases.Account.Queries.GetUserInfo;

public sealed record GetUserInfoQuery : IQuery<UserAccountModel>;