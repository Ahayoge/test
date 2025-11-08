using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(ResetPasswordModel Model) : ICommand;