using AutoMapper;
using FluentValidation;
using InpadStoreServer.Domain.Email;

namespace InpadStoreServer.Api.Controllers.Landing.Models;

/// <summary>
/// Leads request
/// </summary>
public class LeadsRequest
{
    /// <summary>
    /// Full name
    /// </summary>
    public required string FullName { get; set; }
    
    /// <summary>
    /// Phone number
    /// </summary>
    public required string PhoneNumber { get; set; }
    
    /// <summary>
    /// Email
    /// </summary>
    public required string Email { get; set; }
}

/// <summary>
/// Validation rules for <see cref="LeadsRequest"/>
/// </summary>
public class LeadsRequestValidator : AbstractValidator<LeadsRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public LeadsRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty();
        RuleFor(x => x.PhoneNumber).NotEmpty();
        RuleFor(x => x.Email).EmailAddress();
    }
}

/// <summary>
/// Mapping rules for <see cref="LeadsRequestProfile"/>
/// </summary>
public class LeadsRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public LeadsRequestProfile()
    {
        CreateMap<LeadsRequest, LeadsModel>();
    }
}