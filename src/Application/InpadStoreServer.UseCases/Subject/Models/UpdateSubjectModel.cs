using AutoMapper;

namespace InpadStoreServer.UseCases.Subject.Models;

public class UpdateSubjectModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Region { get; set; }
    public required double CorrectionFactor { get; set; }
    public required int Floors { get; set; }
    public required double TotalArea { get; set; }
    public required string Customer { get; set; }
}

public class UpdateSubjectModelProfile : Profile
{
    public UpdateSubjectModelProfile()
    {
        CreateMap<UpdateSubjectModel, Domain.Subject>()
            .ForMember(x => x.Id, opt => opt.Ignore());
    }
}