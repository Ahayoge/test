using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmSubjects.Models;

public class UpdateWarmSubjectModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Customer { get; set; }
    public required string Region { get; set; }
    public int Temperature { get; set; }
    public double TotalArea { get; set; }
}

public class UpdateWarmSubjectModelProfile : Profile
{
    public UpdateWarmSubjectModelProfile()
    {
        CreateMap<UpdateWarmSubjectModel, WarmSubject>()
            .ForMember(x => x.Id, x => x.Ignore());
    }
}