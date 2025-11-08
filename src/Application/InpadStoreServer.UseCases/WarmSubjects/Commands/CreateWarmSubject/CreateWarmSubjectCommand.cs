using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.UseCases.WarmSubjects.Commands.CreateWarmSubject;

public sealed record CreateWarmSubjectCommand(CreateWarmSubjectModel Model) : ICommand<WarmSubjectModel>;