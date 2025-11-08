using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Commands.UpdateSection;

public sealed record UpdateSectionCommand(UpdateSectionModel Model) : ICommand<SectionModel>;