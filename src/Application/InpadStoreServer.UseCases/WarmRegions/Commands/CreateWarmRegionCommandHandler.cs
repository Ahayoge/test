using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;

namespace InpadStoreServer.UseCases.WarmRegions.Commands;

internal sealed class CreateWarmRegionCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<CreateWarmRegionCommand>
{
    public async Task<Result> Handle(CreateWarmRegionCommand request, CancellationToken cancellationToken)
    {
        if (IsUniqueName(request.Model.Name) is false)
            return WarmRegionErrors.AlreadyExist(request.Model.Name);

        if (HasSameState(request.Model.State) is false)
            return WarmRegionErrors.NotFound(request.Model.State);

        var warmRegions = mapper.Map<WarmRegion>(request.Model);
        unitOfWork.WarmRegionRepository.Insert(warmRegions);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }

    private bool IsUniqueName(string name)
    {
        var warmRegion = unitOfWork.WarmRegionRepository
            .GetAll()
            .FirstOrDefault(x => x.Name.ToLower().Contains(name.ToLower()));

        return warmRegion is null;
    }

    private bool HasSameState(string state)
    {
        var warmRegion = unitOfWork.WarmRegionRepository
            .GetAll()
            .FirstOrDefault(x => x.State.ToLower().Contains(state.ToLower()));

        return warmRegion is not null;
    }
}