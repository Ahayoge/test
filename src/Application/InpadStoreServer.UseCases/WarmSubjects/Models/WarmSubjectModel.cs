using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmSubjects.Models;

public class WarmSubjectModel
{
    public Guid Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Region { get; set; }
    
    public required int Temperature { get; set; }
    
    public required double TotalArea { get; set; }
    
    public required string Customer { get; set; }
    
    public required DateTime CreatedAt { get; set; }
}

public class WarmSubjectModelProfile : Profile
{
    public WarmSubjectModelProfile()
    {
        CreateMap<WarmSubject, WarmSubjectModel>()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid));
    }
}