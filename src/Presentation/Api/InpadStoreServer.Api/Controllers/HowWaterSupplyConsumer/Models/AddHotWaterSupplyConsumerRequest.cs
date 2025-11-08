using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;

namespace InpadStoreServer.Api.Controllers.HowWaterSupplyConsumer.Models;

/// <summary>
/// CreateHotWaterSupplyConsumerRequest
/// </summary>
public class AddHotWaterSupplyConsumerRequest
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
/// Validation rules for <see cref="AddHotWaterSupplyConsumerRequest"/>
/// </summary>
public class AddHotWaterSupplyConsumerRequestValidator : AbstractValidator<AddHotWaterSupplyConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public AddHotWaterSupplyConsumerRequestValidator()
    {
        RuleFor(x => x.WarmSectionId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.CustomName).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="AddHotWaterSupplyConsumerRequest"/>
/// </summary>
public class AddHotWaterSupplyConsumerRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public AddHotWaterSupplyConsumerRequestProfile()
    {
        CreateMap<AddHotWaterSupplyConsumerRequest, AddHotWaterSupplyConsumerModel>();
    }
}