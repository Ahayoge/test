using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.Api.Controllers.Auth.Models;

/// <summary>
/// 
/// </summary>
public class VerifyEmailRequest
{
    /// <summary>
    /// Email
    /// </summary>
    public required string Email { get; set; }
    
    /// <summary>
    /// Email verification token
    /// </summary>
    public required string Token { get; set; }
}

/// <summary>
/// Validation rules for <see cref="VerifyEmailRequestValidator"/>
/// </summary>
public class VerifyEmailRequestValidator : AbstractValidator<VerifyEmailRequest>
{
    /// <summary>
    /// Ctor for <see cref="VerifyEmailRequestValidator"/>
    /// </summary>
    public VerifyEmailRequestValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress();

        RuleFor(x => x.Token)
            .NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="VerifyEmailRequest"/>
/// </summary>
public class VerifyEmailRequestProfile : Profile
{
    /// <summary>
    /// Ctor for <see cref="VerifyEmailRequestProfile"/>
    /// </summary>
    public VerifyEmailRequestProfile()
    {
        CreateMap<VerifyEmailRequest, VerifyEmailModel>();
    }
}

