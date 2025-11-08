using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.UseCases.WarmSubjects.Queries.GetWarmSubject;

internal sealed class GetWarmSubjectByIdQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IQueryHandler<GetWarmSubjectByIdQuery, WarmSubjectModel>
{
    public async Task<Result<WarmSubjectModel>> Handle(GetWarmSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSubjectRepository.GetByIdAsync(request.Id, cancellationToken) is not { } subject)
            return WarmSubjectErrors.NotFound(request.Id);
        
        return mapper.Map<WarmSubjectModel>(subject);
    }
}