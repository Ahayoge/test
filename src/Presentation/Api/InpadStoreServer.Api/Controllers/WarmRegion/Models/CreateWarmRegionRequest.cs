using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.WarmRegions.Models;

namespace InpadStoreServer.Api.Controllers.WarmRegion.Models;

/// <summary>
/// Create warm subject request
/// </summary>
public class CreateWarmRegionRequest
{
    /// <summary>
    /// Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// State
    /// </summary>
    public required string State { get; set; }
    
    /// <summary>
    /// Temperature
    /// </summary>
    public int Temperature { get; set; }
}

/// <summary>
/// Validation rules for <see cref="CreateWarmRegionRequest"/>
/// </summary>
public class CreateWarmRegionRequestValidator : AbstractValidator<CreateWarmRegionRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateWarmRegionRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.State).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="CreateWarmRegionRequest"/>
/// </summary>
public class CreateWarmRegionRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateWarmRegionRequestProfile()
    {
        CreateMap<CreateWarmRegionRequest, CreateWarmRegionModel>();
    }
}