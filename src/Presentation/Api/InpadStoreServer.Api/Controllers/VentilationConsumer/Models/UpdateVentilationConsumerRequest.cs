using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.VentilationConsumers.Models;

namespace InpadStoreServer.Api.Controllers.VentilationConsumer.Models;

/// <summary>
/// UpdateVentilationConsumerRequest
/// </summary>
public class UpdateVentilationConsumerRequest
{
    /// <summary>
    /// Consumer id
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// WarmSectionId
    /// </summary>
    public Guid WarmSectionId { get; set; }
    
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
/// Validation rules for <see cref="UpdateVentilationConsumerRequest"/>
/// </summary>
public class UpdateVentilationConsumerRequestValidator : AbstractValidator<UpdateVentilationConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateVentilationConsumerRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.WarmSectionId).NotEmpty();
        RuleFor(x => x.CustomName).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateVentilationConsumerRequest"/>
/// </summary>
public class UpdateVentilationConsumerRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateVentilationConsumerRequestProfile()
    {
        CreateMap<UpdateVentilationConsumerRequest, UpdateVentilationConsumerModel>();
    }
}