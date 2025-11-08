using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Role.Models;

namespace InpadStoreServer.UseCases.Role.Commands.ChangeUserRole;

public sealed record ChangeUserRoleCommand(UserRoleModel Model) : ICommand;