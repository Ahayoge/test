using AutoMapper;
using FluentValidation;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.UseCases.Licenses.Models;

namespace InpadStoreServer.Api.Controllers.License.Models;

/// <summary>
/// User license request
/// </summary>
public class LicenseRequest
{
    /// <summary>
    /// Email
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email { get; init; } 
    
    /// <summary>
    /// License Type
    /// </summary>
    /// <example>Trial7</example>
    public required LicenseType LicenseType { get; init; }
}

/// <inheritdoc />
public class LicenseRequestValidator : AbstractValidator<LicenseRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public LicenseRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

/// <inheritdoc />
public class LicenseRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public LicenseRequestProfile()
    {
        CreateMap<LicenseRequest, LicenseModel>();
    }
}