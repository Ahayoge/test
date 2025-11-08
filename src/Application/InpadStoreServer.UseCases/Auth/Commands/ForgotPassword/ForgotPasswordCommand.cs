using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(ForgotPasswordModel Model) : ICommand;