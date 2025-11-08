using InpadStoreServer.Application.Abstraction.Messaging;

namespace InpadStoreServer.UseCases.Licenses.Commands.CancelUserLicense;

public sealed record RemoveUserLicenseCommand(string Email) : ICommand;