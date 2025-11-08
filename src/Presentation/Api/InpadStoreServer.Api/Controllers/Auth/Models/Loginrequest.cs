using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.Api.Controllers.Auth.Models;

/// <summary>
/// Login request
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// The user's email address which acts as a user name.
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email { get; init; }

    /// <summary>
    /// The user's password.
    /// </summary>
    /// <example>passw0rd</example>
    public required string Password { get; init; }
}

/// <summary>
/// Validations rules for <see cref="LoginRequest"/>
/// </summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    /// <summary>
    /// Ctor for <see cref="LoginRequestValidator"/>
    /// </summary>
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="LoginRequest"/>
/// </summary>
public class LoginRequestProfile : Profile
{
    /// <summary>
    /// Ctor for <see cref="LoginRequestProfile"/>
    /// </summary>
    public LoginRequestProfile()
    {
        CreateMap<LoginRequest, LoginModel>();
    }
}