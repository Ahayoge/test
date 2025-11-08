using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.Auth.Commands.ResendEmail;

public sealed record ResendEmailCommand(string Email) : ICommand;