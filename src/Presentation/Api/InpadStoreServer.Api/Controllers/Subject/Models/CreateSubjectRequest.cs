using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.Api.Controllers.Subject.Models;

/// <summary>
/// Create Subject request
/// </summary>
public class CreateSubjectRequest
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
public class CreateSubjectRequestValidator : AbstractValidator<CreateSubjectRequest>
{
    /// <summary>
    /// Ctor for <see cref="CreateSubjectRequestValidator"/>
    /// </summary>
    public CreateSubjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(255);

        RuleFor(x => x.Region)
            .NotEmpty();

        RuleFor(x => x.CorrectionFactor)
            .Must(x => x is > 0 and < 1);
        
        RuleFor(x => x.TotalArea)
            .Must(x => x >= 0);

        RuleFor(x => x.Customer)
            .MaximumLength(255);
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateSubjectRequest"/>
/// </summary>
public class CreateSubjectRequestProfile : Profile
{
    /// <summary>
    /// Ctor for <see cref="CreateSubjectRequestProfile"/>
    /// </summary>
    public CreateSubjectRequestProfile()
    {
        CreateMap<CreateSubjectRequest, CreateSubjectModel>();
    }
} 