using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Auth.Commands.Login;

public sealed record LoginCommand(LoginModel Model) : ICommand<AuthModel>;
