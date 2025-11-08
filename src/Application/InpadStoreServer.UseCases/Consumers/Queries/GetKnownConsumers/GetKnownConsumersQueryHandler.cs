using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Consumers.Queries.GetKnownConsumers;

internal sealed class GetKnownConsumersQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILicenseService licenseService)
    : IQueryHandler<GetKnownConsumersQuery, PagedList<KnownConsumerModel>>
{
    private static readonly string[] AvailableConsumersForLimitedAccess = [ "квартиры", "сети" ];
    
    public async Task<Result<PagedList<KnownConsumerModel>>> Handle(
        GetKnownConsumersQuery request, CancellationToken cancellationToken)
    {
        var consumerQuery = unitOfWork.KnownConsumerRepository.GetAll();
        
        var query = request.Query;
        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            consumerQuery = consumerQuery.Where(x => x.Name.ToLower().Contains(query.Name.ToLower()));
        }

        if (await licenseService.HasLimitedAccess())
        {
            consumerQuery = consumerQuery.Where(x =>
                x.Name.ToLower().Contains(AvailableConsumersForLimitedAccess[0].ToLower()) ||
                x.Name.ToLower().Contains(AvailableConsumersForLimitedAccess[1].ToLower()));
        }

        consumerQuery = consumerQuery
            .Where(x => !x.SubjectId.HasValue || (x.SubjectId.HasValue && x.Subject.Uid == request.SubjectId))
            .OrderBy(x => x.SubjectId);
        
        var consumerResponseQuery = consumerQuery.Select(x => mapper.Map<KnownConsumerModel>(x));

        var pagedList =  await PagedList<KnownConsumerModel>
                .CreatAsync(consumerResponseQuery, query.Page, query.PageSize)
                .ConfigureAwait(false);
        
        return pagedList;
    }
}