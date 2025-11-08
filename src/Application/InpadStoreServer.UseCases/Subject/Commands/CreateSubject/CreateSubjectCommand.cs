using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Commands.CreateSubject;

public sealed record CreateSubjectCommand(CreateSubjectModel Model) : ICommand<SubjectModel>;