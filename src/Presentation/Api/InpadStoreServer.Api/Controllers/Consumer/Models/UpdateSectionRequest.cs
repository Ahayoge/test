using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Update input device request
/// </summary>
public class UpdateSectionRequest
{
    /// <summary>
    /// Unique input device
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// VRU name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Power limit
    /// </summary>
    public double PowerLimit { get; set; }
    
    /// <summary>
    /// Floors
    /// </summary>
    public double Floors { get; set; }
}

/// <summary>
/// Validation rules for <see cref="UpdateSectionRequest"/>
/// </summary>
public class UpdateInputDeviceRequestValidator : AbstractValidator<UpdateSectionRequest>
{
    /// <summary>
    /// Constructor
    /// </summary>
    public UpdateInputDeviceRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
        
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(150);

        RuleFor(x => x.PowerLimit)
            .GreaterThanOrEqualTo(0);
        
        RuleFor(x => x.Floors)
            .GreaterThan(0);
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateSectionRequest"/>
/// </summary>
public class UpdateInputDeviceRequestProfile : Profile
{
    /// <summary>
    /// Constructor
    /// </summary>
    public UpdateInputDeviceRequestProfile()
    {
        CreateMap<UpdateSectionRequest, UpdateSectionModel>();
    }
}