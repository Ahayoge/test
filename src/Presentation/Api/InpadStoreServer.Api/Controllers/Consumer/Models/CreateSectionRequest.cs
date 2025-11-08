using AutoMapper;
using FluentValidation;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.UseCases.Consumers.Models;
using InpadStoreServer.UseCases.Sections.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Create input device request
/// </summary>
public class CreateSectionRequest
{
    /// <summary>
    /// Unique subject id
    /// </summary>
    public Guid SubjectId { get; set; }
    
    /// <summary>
    /// Section name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Power limit
    /// </summary>
    public double PowerLimit { get; set; }

    /// <summary>
    /// Floor count
    /// </summary>
    public int Floors { get; set; }

    /// <summary>
    /// List of consumers
    /// </summary>
    public List<CreateConsumerForSection> Consumers { get; set; } = [];
}

/// <summary>
/// Create consumer for section
/// </summary>
public class CreateConsumerForSection
{
    /// <summary>
    /// Consumer name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Quantity
    /// </summary>
    /// <example>5</example>
    public int Quantity { get; set; }
    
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
    /// Consumer type (Apartment | Elevator | Other)
    /// </summary>
    public ConsumerType ConsumerType { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateConsumerForSection"/>
/// </summary>
public class CreateConsumerForSectionValidator : AbstractValidator<CreateConsumerForSection>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateConsumerForSectionValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(150);

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.InstalledCapacityPerUnit)
            .GreaterThan(0);

        RuleFor(x => x.Cosj)
            .Must(x => x is >= 0 and <= 1);

        RuleFor(x => x.MeasureUnit)
            .NotEmpty();

        RuleFor(x => x.ConsumerType)
            .NotEmpty();
    }
}


/// <summary>
/// Mapping rules for <see cref="CreateConsumerForSection"/>
/// </summary>
public class CreateConsumerForSectionProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateConsumerForSectionProfile()
    {
        CreateMap<CreateConsumerForSection, CreateConsumerModel>();
    }
}

/// <summary>
/// Validation rules for <see cref="CreateSectionRequest"/>
/// </summary>
public class CreateSectionRequestValidator : AbstractValidator<CreateSectionRequest>
{
    /// <summary>
    /// Constructor
    /// </summary>
    public CreateSectionRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(150);

        RuleFor(x => x.Floors)
            .GreaterThan(0);

        RuleFor(x => x.PowerLimit)
            .GreaterThanOrEqualTo(0);
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateSectionRequest"/>
/// </summary>
public class CreateSectionRequestProfile : Profile
{
    /// <summary>
    /// Constructor
    /// </summary>
    public CreateSectionRequestProfile()
    {
        CreateMap<CreateSectionRequest, SectionModel>();
    }
}