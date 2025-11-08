using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

namespace InpadStoreServer.Api.Controllers.HowWaterSupplyConsumer.Models;

/// <summary>
/// UpdateHotWaterSupplyConsumerRequest
/// </summary>
public class UpdateHotWaterSupplyConsumerRequest
{
    /// <summary>
    /// Consumer id
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Warm section id
    /// </summary>
    public Guid WarmSectionId { get; set; }
    
    /// <summary>
    /// Custom name
    /// </summary>
    public required string CustomName { get; set; }
    
    /// <summary>
    /// Hot water temperature
    /// </summary>
    public int Th { get; set; } = 65;

    /// <summary>
    /// Cold water temperature
    /// </summary>
    public int Tc { get; set; } = 5;
    
    /// <summary>
    /// Q hour
    /// </summary>
    public double QHour { get; set; }
}

/// <summary>
/// Validation rules for <see cref="UpdateHotWaterSupplyConsumerRequest"/>
/// </summary>
public class UpdateHotWaterSupplyConsumerRequestValidator : AbstractValidator<UpdateHotWaterSupplyConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateHotWaterSupplyConsumerRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.WarmSectionId).NotEmpty();
        RuleFor(x => x.CustomName).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateHotWaterSupplyConsumerRequest"/>
/// </summary>
public class UpdateHotWaterSupplyConsumerRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateHotWaterSupplyConsumerRequestProfile()
    {
        CreateMap<UpdateHotWaterSupplyConsumerRequest, UpdateHotWaterSupplyConsumerModel>();
    }
}