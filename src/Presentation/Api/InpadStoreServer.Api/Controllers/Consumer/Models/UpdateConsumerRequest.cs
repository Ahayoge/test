using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Update consumer model
/// </summary>
public class UpdateConsumerRequest
{
    /// <summary>
    /// Unique consumer id
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Unique section id
    /// </summary>
    public Guid SectionId { get; set; }
    
    /// <summary>
    /// Known consumer id (optional)
    /// </summary>
    public Guid? KnownConsumerId { get; set; }
    
    /// <summary>
    /// Custom name
    /// </summary>
    public required string CustomName { get; set; }
    
    /// <summary>
    /// Qunatity
    /// </summary>
    public double Quantity { get; set; }
    
    /// <summary>
    /// Powerfull
    /// </summary>
    public double InstalledCapacityPerUnit { get; set; }
}

/// <summary>
/// Validation rules for <see cref="UpdateConsumerRequest"/>
/// </summary>
public class UpdateConsumerRequestValidator : AbstractValidator<UpdateConsumerRequest>
{
    /// <summary>
    /// Constructor
    /// </summary>
    public UpdateConsumerRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.SectionId)
            .NotEmpty();

        RuleFor(x => x.CustomName)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.InstalledCapacityPerUnit)
            .GreaterThan(0);
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateConsumerRequest"/>
/// </summary>
public class UpdateConsumerRequestProfile : Profile
{
    /// <summary>
    /// Constructor
    /// </summary>
    public UpdateConsumerRequestProfile()
    {
        CreateMap<UpdateConsumerRequest, UpdateConsumerModel>();
    }
}