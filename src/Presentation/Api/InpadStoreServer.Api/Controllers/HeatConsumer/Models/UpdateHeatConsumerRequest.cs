using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.HeatConsumers.Models;

namespace InpadStoreServer.Api.Controllers.HeatConsumer.Models;

/// <summary>
/// UpdateHeatConsumerRequest
/// </summary>
public class UpdateHeatConsumerRequest
{
    /// <summary>
    /// Heat consumer id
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
/// Validation rules for <see cref="UpdateHeatConsumerRequest"/>
/// </summary>
public class UpdateHeatConsumerRequestValidator : AbstractValidator<UpdateHeatConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateHeatConsumerRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.WarmSectionId).NotEmpty();
        RuleFor(x => x.CustomName).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateHeatConsumerRequest"/>
/// </summary>
public class UpdateHeatConsumerRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateHeatConsumerRequestProfile()
    {
        CreateMap<UpdateHeatConsumerRequest, UpdateHeatConsumerModel>();
    }
}