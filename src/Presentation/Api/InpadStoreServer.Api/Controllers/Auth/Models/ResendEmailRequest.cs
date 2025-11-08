using FluentValidation;

namespace InpadStoreServer.Api.Controllers.Auth.Models;

/// <summary>
/// Resend email confirmation request
/// </summary>
public class ResendEmailConfirmationRequest
{
    /// <summary>
    /// Email
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email{ get; set; }    
}

/// <summary>
/// Validations rules for <see cref="ResendEmailConfirmationRequest"/>
/// </summary>
public class ResendEmailRequestConfirmationValidator : AbstractValidator<ResendEmailConfirmationRequest>
{
    /// <summary>
    /// Constructor
    /// </summary>
    public ResendEmailRequestConfirmationValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress();
    }
}