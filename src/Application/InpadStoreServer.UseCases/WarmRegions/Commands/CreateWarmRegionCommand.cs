using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.UseCases.WarmRegions.Commands;

public sealed record CreateWarmRegionCommand(CreateWarmRegionModel Model) : ICommand;