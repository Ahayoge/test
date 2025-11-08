using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Commands.CreateSection;

public sealed record CreateSectionCommand(CreateSectionModel Model) : ICommand<SectionModel>;