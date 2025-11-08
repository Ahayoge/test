using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.Auth.Commands.Logout;

public sealed record LogoutCommand(string UserId) : ICommand;