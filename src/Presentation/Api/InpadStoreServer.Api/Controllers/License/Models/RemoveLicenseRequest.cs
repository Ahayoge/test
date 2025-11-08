using FluentValidation;

namespace InpadStoreServer.Api.Controllers.License.Models;

/// <summary>
/// Remove user request
/// </summary>
public class RemoveLicenseRequest
{
    /// <summary>
    /// Email
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email { get; set; }
}

/// <inheritdoc />
public class RemoveLicenseRequestValidator : AbstractValidator<RemoveLicenseRequest>
{
    /// <inheritdoc />
    public RemoveLicenseRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}