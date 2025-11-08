using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.VentilationConsumers.Models;

namespace InpadStoreServer.Api.Controllers.VentilationConsumer.Models;

/// <summary>
/// AddVentilationConsumerRequest
/// </summary>
public class AddVentilationConsumerRequest
{
    /// <summary>
    /// WarmSectionId
    /// </summary>
    public Guid WarmSectionId { get; set; }
    
    /// <summary>
    /// Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Custom name
    /// </summary>
    public required string CustomName { get; set; }
    
    /// <summary>
    /// Outdoor temperature
    /// </summary>
    public int To { get; set; }
    
    /// <summary>
    /// Indoor temperature
    /// </summary>
    public int Ti { get; set; }
    
    /// <summary>
    /// Air consumption
    /// </summary>
    public double Q { get; set; }
}

/// <summary>
/// Validation rules for <see cref="AddVentilationConsumerRequest"/>
/// </summary>
public class AddVentilationConsumerRequestValidator : AbstractValidator<AddVentilationConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public AddVentilationConsumerRequestValidator()
    {
        RuleFor(x => x.WarmSectionId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.CustomName).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="AddVentilationConsumerRequest"/>
/// </summary>
public class AddVentilationConsumerProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public AddVentilationConsumerProfile()
    {
        CreateMap<AddVentilationConsumerRequest, AddVentilationConsumerModel>();
    }
}