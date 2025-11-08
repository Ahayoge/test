using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.WarmSections.Commands.DeleteWarmSection;

public sealed record DeleteWarmSectionCommand(Guid WarmSectionId) : ICommand;