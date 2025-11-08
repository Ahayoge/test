using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Account.Models;

namespace InpadStoreServer.UseCases.Account.Commands.UpdateUserInfo;

public sealed record UpdateUserInfoCommand(UpdateUserAccountInfoModel Model) : ICommand;