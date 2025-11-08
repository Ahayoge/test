using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.UseCases.WarmSections.Commands.CreateWarmSection;

public sealed record CreateWarmSectionCommand(CreateWarmSectionModel Model) : ICommand<WarmSectionModel>;