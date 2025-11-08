using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.WarmSubjects.Commands.DeleteWarmSubject;

public sealed record DeleteWarmSubjectCommand(Guid WarmSubjectId) : ICommand;