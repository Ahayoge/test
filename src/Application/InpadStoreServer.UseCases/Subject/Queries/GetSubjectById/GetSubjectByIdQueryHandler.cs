using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Queries.GetSubjectById;

internal sealed class GetSubjectByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IQueryHandler<GetSubjectByIdQuery, SubjectModel>
{
    public async Task<Result<SubjectModel>> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository
            .GetByIdAsync(request.SubjectId, cancellationToken)
            .ConfigureAwait(false);

        if (subject is null)
        {
            return SubjectErrors.NotFound(request.SubjectId);
        }

        return mapper.Map<SubjectModel>(subject);
    }
}