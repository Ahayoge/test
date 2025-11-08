using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Role.Models;

namespace InpadStoreServer.Api.Controllers.Role.Models;

/// <summary>
/// Add user role request
/// </summary>
public class UserRoleRequest
{
    /// <summary>
    /// Email
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email { get; set; }
    
    /// <summary>
    /// Role
    /// </summary>
    public Domain.Enums.Role Role { get; set; }
}

/// <inheritdoc/>
public class UserRoleRequestValidator : AbstractValidator<UserRoleRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UserRoleRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
    }
}

/// <inheritdoc/>
public class UserRoleRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UserRoleRequestProfile()
    {
        CreateMap<UserRoleRequest, UserRoleModel>();
    }
}