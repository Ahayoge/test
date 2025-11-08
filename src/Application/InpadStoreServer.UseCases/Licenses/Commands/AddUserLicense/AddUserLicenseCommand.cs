using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.Licenses.Models;

namespace InpadStoreServer.UseCases.Licenses.Commands.AddUserLicense;

public sealed record AddUserLicenseCommand(LicenseModel Model) : ICommand;