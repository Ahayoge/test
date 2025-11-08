using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Email;

namespace InpadStoreServer.UseCases.Landing.Commands.Leads;

public sealed record LeadsCommand(LeadsModel Model) : ICommand;