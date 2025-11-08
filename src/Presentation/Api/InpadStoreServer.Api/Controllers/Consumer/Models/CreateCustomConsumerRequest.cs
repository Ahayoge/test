using AutoMapper;
using FluentValidation;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Create custom consumer request
/// </summary>
public class CreateCustomConsumerRequest
{
    /// <summary>
    /// Unique subject id
    /// </summary>
    public Guid SubjectId {get; set;}
    
    /// <summary>
    /// Unique section id
    /// </summary>
    public Guid SectionId { get; set; }
    
    /// <summary>
    /// Consumer name
    /// </summary>
    public required string Name { get; set; }
    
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
    
    /// <summary>
    /// Cosj
    /// </summary>
    /// <example>0.85</example>
    public double Cosj { get; set; }
    
    /// <summary>
    /// Measure unit (единицы измерения)
    /// </summary>
    public required string MeasureUnit { get; set; }
    
    /// <summary>
    /// Consumer type (Apartment, Elevator, Other)
    /// </summary>
    /// <example>Apartment</example>
    public ConsumerType ConsumerType { get; set; }
    
    /// <summary>
    /// Consumer group
    /// </summary>
    /// <example>Unknown</example>
    public ConsumerGroup ConsumerGroup { get; set; }
    
    /// <summary>
    /// Consumer Category
    /// </summary>
    /// <example>One</example>
    public ConsumerCategory ConsumerCategory { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateCustomConsumerRequest"/>
/// </summary>
public class CreateCustomConsumerRequestValidator : AbstractValidator<CreateCustomConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateCustomConsumerRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty();
        
        RuleFor(x => x.SectionId)
            .NotEmpty();
        
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.SectionId)
            .NotEmpty();

        RuleFor(x => x.InstalledCapacityPerUnit)
            .GreaterThan(0);

        RuleFor(x => x.Cosj)
            .Must(x => x is >= 0 and <= 1);

        RuleFor(x => x.MeasureUnit)
            .NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateCustomConsumerRequest"/>
/// </summary>
public class CreateCustomConsumerProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateCustomConsumerProfile()
    {
        CreateMap<CreateCustomConsumerRequest, CustomConsumerModel>();
    }
}