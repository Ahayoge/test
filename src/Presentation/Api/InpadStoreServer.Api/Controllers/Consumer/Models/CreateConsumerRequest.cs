using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Create consumer model
/// </summary>
public class CreateConsumerRequest
{
    /// <summary>
    /// Unique section id
    /// </summary>
    public Guid SectionId { get; set; }
    
    /// <summary>
    /// Unique known consumer id
    /// </summary>
    public Guid KnownConsumerId { get; set; }
    
    /// <summary>
    /// Custom name
    /// </summary>
    public required string CustomName { get; set; }
    
    /// <summary>
    /// Quantity
    /// </summary>
    /// <example>5</example>
    public double Quantity { get; set; }
    
    /// <summary>
    /// Powerfull
    /// </summary>
    /// <example>3</example>
    public double InstalledCapacityPerUnit { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateConsumerRequest"/>
/// </summary>
public class CreateConsumerRequestValidator : AbstractValidator<CreateConsumerRequest>
{
    /// <summary>
    /// Constructor
    /// </summary>
    public CreateConsumerRequestValidator()
    {
        RuleFor(x => x.KnownConsumerId)
            .NotEmpty();

        RuleFor(x => x.CustomName)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.SectionId)
            .NotEmpty();

        RuleFor(x => x.InstalledCapacityPerUnit)
            .GreaterThan(0);
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateConsumerRequest"/>
/// </summary>
public class CreateConsumerRequestProfile : Profile
{
    /// <summary>
    /// Constructor
    /// </summary>
    public CreateConsumerRequestProfile()
    {
        CreateMap<CreateConsumerRequest, CreateConsumerModel>();
    }
}