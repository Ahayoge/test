using AutoMapper;
using FluentValidation;
using InpadStoreServer.UseCases.Role.Models;

namespace InpadStoreServer.Api.Controllers.Role.Models;

/// <summary>
/// Create role request
/// </summary>
public class CreateRoleRequest
{
    /// <summary>
    /// Role name
    /// </summary>
    public required string RoleName { get; init; }
}

/// <inheritdoc />
public class CreateRoleRequestValidator : AbstractValidator<CreateRoleRequest>
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateRoleRequestValidator()
    {
        RuleFor(r => r.RoleName).NotEmpty();
    }
}

/// <inheritdoc />
public class CreateRoleRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public CreateRoleRequestProfile()
    {
        CreateMap<CreateRoleRequest, CreateRoleModel>();
    }
}