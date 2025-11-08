using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.Api.Controllers.WarmSection.Models;

/// <summary>
/// Create warm section request
/// </summary>
public class CreateWarmSectionRequest
{
    /// <summary>
    /// Unique warm subject id
    /// </summary>
    public Guid WarmSubjectId { get; set; }
    
    /// <summary>
    /// Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Floor count
    /// </summary>
    public int Floors { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateWarmSectionRequest"/>
/// </summary>
public class CreateWarmSectionRequestValidator : AbstractValidator<CreateWarmSectionRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateWarmSectionRequestValidator()
    {
        RuleFor(x => x.WarmSubjectId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Floors).GreaterThan(0);
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateWarmSectionRequest"/>
/// </summary>
public class CreateWarmSectionRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateWarmSectionRequestProfile()
    {
        CreateMap<CreateWarmSectionRequest, CreateWarmSectionModel>();
    }
}