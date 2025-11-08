using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Commands.UpdateSubject;

public sealed record UpdateSubjectCommand(UpdateSubjectModel Model) : ICommand<SubjectModel>;