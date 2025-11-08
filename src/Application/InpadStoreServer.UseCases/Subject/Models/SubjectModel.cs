using AutoMapper;

namespace InpadStoreServer.UseCases.Subject.Models;

public class SubjectModel
{
    /// <summary>
    /// Unique Subject id
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Subject Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Subject Description (optional)
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Region
    /// </summary>
    public required string Region { get; set; }
    
    /// <summary>
    /// Correction factor
    /// </summary>
    /// <example>0,81</example>
    public required double CorrectionFactor { get; set; }
    
    /// <summary>
    /// Total area
    /// </summary>
    /// <example>100,5</example>
    public required double TotalArea { get; set; }
    
    /// <summary>
    /// Customer name
    /// </summary>
    /// <example>Alex</example>
    public required string Customer { get; set; }
    
    /// <summary>
    /// Created date time
    /// </summary>
    public required DateTime CreatedAt { get; set; }
}

public class SubjectModelProfile : Profile
{
    public SubjectModelProfile()
    {
        CreateMap<SubjectModel, Domain.Subject>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(x => x.Id, opt => opt.MapFrom(x => x.Uid));
    }
}