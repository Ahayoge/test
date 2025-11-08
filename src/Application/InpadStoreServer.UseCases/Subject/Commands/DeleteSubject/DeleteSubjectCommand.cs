using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.Subject.Commands.DeleteSubject;

public sealed record DeleteSubjectCommand(Guid SubjectId) : ICommand;