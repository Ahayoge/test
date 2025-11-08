using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.UseCases.Auth.Commands.VerifyEmail;

public sealed record VerifyEmailCommand(VerifyEmailModel Model) : ICommand;