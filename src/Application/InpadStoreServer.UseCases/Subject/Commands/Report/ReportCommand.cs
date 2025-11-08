using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Commands.Report;

public sealed record ReportCommand(Guid SubjectId) : ICommand<FileModel>;