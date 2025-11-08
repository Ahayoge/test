using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.UseCases.WarmSubjects.Commands.UpdateWarmSubject;

internal sealed class UpdateWarmSubjectCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICommandHandler<UpdateWarmSubjectCommand, WarmSubjectModel>
{
    public async Task<Result<WarmSubjectModel>> Handle(UpdateWarmSubjectCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.WarmSubjectRepository.GetByIdAsync(request.Model.Id, cancellationToken) is not { } warmSubject) 
            return WarmSubjectErrors.NotFound(request.Model.Id);
        
        mapper.Map(request.Model, warmSubject);
        unitOfWork.WarmSubjectRepository.Update(warmSubject);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<WarmSubjectModel>(warmSubject);
    }
}