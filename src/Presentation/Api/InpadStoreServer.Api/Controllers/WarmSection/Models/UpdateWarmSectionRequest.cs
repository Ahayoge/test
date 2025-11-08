using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.WarmSections.Models;

namespace InpadStoreServer.Api.Controllers.WarmSection.Models;

/// <summary>
/// Update warm section request
/// </summary>
public class UpdateWarmSectionRequest
{
    /// <summary>
    /// Warm section id
    /// </summary>
    public Guid Id { get; set; }
    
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
/// Validation rules for <see cref="UpdateWarmSectionRequest"/>
/// </summary>
public class UpdateWarmSectionRequestValidator : AbstractValidator<UpdateWarmSectionRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateWarmSectionRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Floors).GreaterThan(0);
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateWarmSectionRequest"/>
/// </summary>
public class UpdateWarmSectionRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateWarmSectionRequestProfile()
    {
        CreateMap<UpdateWarmSectionRequest, UpdateWarmSectionModel>();
    }
}