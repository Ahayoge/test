using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.UseCases.WarmSubjects.Commands.UpdateWarmSubject;

public sealed record UpdateWarmSubjectCommand(UpdateWarmSubjectModel Model) : ICommand<WarmSubjectModel>;