using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.WarmSubjects.Models;

namespace InpadStoreServer.Api.Controllers.WarmSubject.Models;

/// <summary>
/// Update warm subject request
/// </summary>
public class UpdateWarmSubjectRequest
{
    /// <summary>
    /// Unique warm subject id
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Customer
    /// </summary>
    public required string Customer { get; set; }
    
    /// <summary>
    /// Region
    /// </summary>
    public required string Region { get; set; }
    
    /// <summary>
    /// Temperature
    /// </summary>
    public int Temperature { get; set; }
    
    /// <summary>
    /// Total area
    /// </summary>
    public double TotalArea { get; set; }
}

/// <summary>
/// Validation rules for <see cref="UpdateWarmSubjectRequest"/>
/// </summary>
public class UpdateWarmSubjectRequestValidator : AbstractValidator<UpdateWarmSubjectRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateWarmSubjectRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Customer).NotEmpty();
        RuleFor(x => x.Region).NotEmpty();
    }
}

/// <summary>
/// Mappings rule for <see cref="UpdateWarmSubjectRequest"/>
/// </summary>
public class UpdateWarmSubjectRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateWarmSubjectRequestProfile()
    {
        CreateMap<UpdateWarmSubjectRequest, UpdateWarmSubjectModel>();
    }
}