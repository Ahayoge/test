using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.UseCases.WarmSections.Commands.UpdateWarmSection;

public sealed record UpdateWarmSectionCommand(UpdateWarmSectionModel Model) : ICommand<WarmSectionModel>;