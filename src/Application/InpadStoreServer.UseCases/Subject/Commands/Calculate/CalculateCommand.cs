using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;

namespace InpadStoreServer.UseCases.Subject.Commands.Calculate;

public sealed record CalculateCommand(Guid SubjectId) : ICommand<CalculationInfo>;