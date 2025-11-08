using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.UseCases.WarmSections.Queries.GetWarmSections;

internal sealed class GetWarmSectionsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IQueryHandler<GetWarmSectionsQuery, IEnumerable<WarmSectionInfoModel>>
{
    public async Task<Result<IEnumerable<WarmSectionInfoModel>>> Handle(GetWarmSectionsQuery request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSubjectRepository.GetByIdAsync(request.WarmSubjectId, cancellationToken) is not { } subject)
            return WarmSubjectErrors.NotFound(request.WarmSubjectId);

        List<WarmSectionInfoModel> sections = [];

        foreach (var section in subject.Sections)
        {
            var sectionModel = await unitOfWork.WarmSectionRepository.GetByIdAsync(section.Uid, cancellationToken);
            sections.Add(mapper.Map<WarmSectionInfoModel>(sectionModel));
        }

        return sections;
    }
}