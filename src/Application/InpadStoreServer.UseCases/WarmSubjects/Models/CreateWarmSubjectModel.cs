using AutoMapper;
using InpadStoreServer.Domain.WarmAggregate;

namespace InpadStoreServer.UseCases.WarmSubjects.Models;

public class CreateWarmSubjectModel
{
    public required string Name { get; set; }
    public required string Customer { get; set; }
    public required string Region { get; set; }
    public int Temperature { get; set; }
    public double TotalArea { get; set; }
}

public class CreateWarmSubjectModelProfile : Profile
{
    public CreateWarmSubjectModelProfile()
    {
        CreateMap<CreateWarmSubjectModel, WarmSubject>();
    }
}