using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.Sections.Commands.DeleteSection;

public sealed record DeleteSectionCommand(Guid SectionId) : ICommand;