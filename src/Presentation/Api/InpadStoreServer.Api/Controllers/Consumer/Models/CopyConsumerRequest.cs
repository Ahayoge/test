using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Copy consumer request
/// </summary>
public class CopyConsumerRequest
{
    /// <summary>
    /// Unique section id
    /// </summary>
    public Guid SectionId { get; set; }
    
    /// <summary>
    /// Unique consumer id
    /// </summary>
    public Guid ConsumerId { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CopyConsumerRequest"/>
/// </summary>
public class CopyConsumerRequestValidator : AbstractValidator<CopyConsumerRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CopyConsumerRequestValidator()
    {
        RuleFor(x => x.SectionId).NotEmpty();
        
        RuleFor(x => x.ConsumerId).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="CopyConsumerRequest"/>
/// </summary>
public class CopyConsumerRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CopyConsumerRequestProfile()
    {
        CreateMap<CopyConsumerRequest, CopyConsumerModel>();
    }
}