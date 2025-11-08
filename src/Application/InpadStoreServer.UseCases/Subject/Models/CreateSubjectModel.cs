using AutoMapper;

namespace InpadStoreServer.UseCases.Subject.Models;

public class CreateSubjectModel
{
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
    public double TotalArea { get; set; }
    
    /// <summary>
    /// Customer name
    /// </summary>
    /// <example>Alex</example>
    public string? Customer { get; set; }
}

public class CreateSubjectModelProfile : Profile
{
    public CreateSubjectModelProfile()
    {
        CreateMap<CreateSubjectModel, Domain.Subject>();
    }
}