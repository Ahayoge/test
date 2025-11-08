using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Account.Models;

namespace InpadStoreServer.Api.Controllers.Account.Models;

/// <summary>
/// Update user account info request
/// </summary>
public class UpdateUserAccountInfoRequest
{
    /// <summary>
    /// Email
    /// </summary>
    /// <example>test@mail.com</example>
    public required string Email { get; set; }

    /// <summary>
    /// Name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Surname
    /// </summary>
    public string? Surname { get; set; }
}

/// <summary>
/// Validation rules for <see cref="UpdateUserAccountInfoRequest"/>
/// </summary>
internal class UpdateUserAccountInfoRequestValidator : AbstractValidator<UpdateUserAccountInfoRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateUserAccountInfoRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        
        RuleFor(x => x.Name).NotEmpty();
    }
}

/// <summary>
/// Mapping rules for <see cref="UpdateUserAccountInfoRequest"/>
/// </summary>
public class UpdateUserAccountInfoRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public UpdateUserAccountInfoRequestProfile()
    {
        CreateMap<UpdateUserAccountInfoRequest, UpdateUserAccountInfoModel>();
    }
}