using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Queries.GetSections;

internal sealed class GetSectionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IQueryHandler<GetSectionsQuery, IEnumerable<SectionModel>>
{
    public async Task<Result<IEnumerable<SectionModel>>> Handle(GetSectionsQuery request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository
            .GetByIdAsync(request.SubjectId, cancellationToken)
            .ConfigureAwait(false);

        if (subject is null)
        {
            return SubjectErrors.NotFound(request.SubjectId);
        }
        
        var result = subject.Sections
            .Select(mapper.Map<SectionModel>)
            .AsEnumerable();

        return Result<IEnumerable<SectionModel>>.Success(result);
    }
}