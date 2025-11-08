using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Account.Models;

namespace InpadStoreServer.UseCases.Account.Commands.ChangePassword;

public record ChangePasswordCommand(ChangePasswordModel Model) : ICommand;