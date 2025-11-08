using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.Api.Controllers.WarmSubject.Models;

/// <summary>
/// Create warm subject request
/// </summary>
public class CreateWarmSubjectRequest
{
    /// <summary>
    /// Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Customer
    /// </summary>
    public required string Customer { get; set; }
    
    /// <summary>
    /// Region
    /// </summary>
    public required string Region { get; set; }
    
    /// <summary>
    /// Temperature
    /// </summary>
    public int Temperature { get; set; }
    
    /// <summary>
    /// Total area
    /// </summary>
    public double TotalArea { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateWarmSubjectRequest"/>
/// </summary>
public class CreateWarmSubjectRequestValidator : AbstractValidator<CreateWarmSubjectRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateWarmSubjectRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Customer).NotEmpty();
        RuleFor(x => x.Region).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateWarmSubjectRequest"/>
/// </summary>
public class CreateWarmSubjectRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateWarmSubjectRequestProfile()
    {
        CreateMap<CreateWarmSubjectRequest, CreateWarmSubjectModel>();
    }
}