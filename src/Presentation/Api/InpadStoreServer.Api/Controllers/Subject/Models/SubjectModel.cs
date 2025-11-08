using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.Api.Controllers.Subject.Models;

/// <summary>
/// Subject request
/// </summary>
public class SubjectRequest
{
    /// <summary>
    /// Unique subject id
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
    /// <example>0.81</example>
    public required double CorrectionFactor { get; set; }
    
    /// <summary>
    /// Total area
    /// </summary>
    /// <example>100.5</example>
    public double TotalArea { get; set; }
    
    /// <summary>
    /// Customer name
    /// </summary>
    /// <example>Alex</example>
    public string? Customer { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateSubjectRequest"/>
/// </summary>
public class SubjectRequestValidator : AbstractValidator<SubjectRequest>
{
    /// <summary>
    /// Ctor for <see cref="SubjectRequestValidator"/>
    /// </summary>
    public SubjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(255);

        RuleFor(x => x.Region)
            .NotEmpty();

        RuleFor(x => x.CorrectionFactor)
            .Must(x => x is > 0 and < 1);
    }
}

/// <summary>
/// Mapping rules for <see cref="SubjectRequest"/>
/// </summary>
public class SubjectRequestProfile : Profile
{
    /// <summary>
    /// Ctor for <see cref="SubjectRequestProfile"/>
    /// </summary>
    public SubjectRequestProfile()
    {
        CreateMap<SubjectRequest, SubjectModel>();
        CreateMap<SubjectRequest, UpdateSubjectModel>();
    }
} 