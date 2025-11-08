using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.HeatConsumers.Models;

namespace InpadStoreServer.Api.Controllers.HeatConsumer.Models;

/// <summary>
/// AddHeatConsumerRequest
/// </summary>
public class AddHeatConsumerRequest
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
    /// Floors
    /// </summary>
    public int Floors { get; set; }
    
    /// <summary>
    /// Outside temperature
    /// </summary>
    public int T { get; set; }
    
    /// <summary>
    /// Total area
    /// </summary>
    public double Area { get; set; }
    
    /// <summary>
    /// Bathrooms
    /// </summary>
    public int Bathrooms { get; set; }
}

/// <summary>
/// Validation rule for <see cref="AddHeatConsumerRequest"/>
/// </summary>
public class AddHeatConsumerRequestValidation : AbstractValidator<AddHeatConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public AddHeatConsumerRequestValidation()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.WarmSectionId).NotEmpty();
        RuleFor(x => x.CustomName).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="AddHeatConsumerRequest"/>
/// </summary>
public class AddHeatConsumerProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public AddHeatConsumerProfile()
    {
        CreateMap<AddHeatConsumerRequest, AddHeatConsumerModel>();
    }
}