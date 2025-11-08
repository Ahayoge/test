using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Auth.Commands.RegisterUser;

public sealed record RegisterUserCommand(RegisterUserModel Model) : ICommand;
