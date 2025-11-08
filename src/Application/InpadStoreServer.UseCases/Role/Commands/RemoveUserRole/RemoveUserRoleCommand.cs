using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Role.Models;

namespace InpadStoreServer.UseCases.Role.Commands.RemoveUserRole;

public sealed record RemoveUserRoleCommand(UserRoleModel Model) : ICommand;