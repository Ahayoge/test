using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Account.Models;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Change password request
/// </summary>
public class ChangePasswordRequest
{
    /// <summary>
    /// User email
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email { get; set; }

    /// <summary>
    /// Old Password
    /// </summary>
    public required string OldPassword { get; set; }

    /// <summary>
    /// New password
    /// </summary>
    public required string NewPassword { get; set; }
}

/// <summary>
/// Validation rules for <see cref="ChangePasswordRequest"/>
/// </summary>
public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.Email).EmailAddress();
        
        RuleFor(x => x.OldPassword).NotEmpty();

        RuleFor(x => x.NewPassword).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="ChangePasswordRequest"/>
/// </summary>
public class ChangePasswordRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public ChangePasswordRequestProfile()
    {
        CreateMap<ChangePasswordRequest, ChangePasswordModel>();
    }
}