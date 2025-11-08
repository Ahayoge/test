using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Role.Models;

namespace InpadStoreServer.UseCases.Role.Commands.CreateRole;

public sealed record CreateRoleCommand(CreateRoleModel Model) : ICommand;