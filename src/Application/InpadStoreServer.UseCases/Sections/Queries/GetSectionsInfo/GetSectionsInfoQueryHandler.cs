using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.UseCases.Sections.Queries.GetSectionsInfo;

internal sealed class GetSectionsInfoQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IQueryHandler<GetSectionsInfoQuery, IEnumerable<SectionInfoModel>>
{
    public async Task<Result<IEnumerable<SectionInfoModel>>> Handle(GetSectionsInfoQuery request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository.GetByIdAsync(request.SubjectId, cancellationToken);
        
        if (subject is null)
            return SubjectErrors.NotFound(request.SubjectId);
        
        var result = new List<SectionInfoModel>();
        foreach (var section in subject.Sections)
        {
            var model = mapper.Map<SectionInfoModel>(section);
            model.Consumers = section.Consumers
                .OrderByDescending(x => x.InstalledCapacity)
                .Select(mapper.Map<ConsumerModel>)
                .ToList();
            result.Add(model);
        }

        return result;
    }
}