using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Controllers.Role.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.Role.Commands.ChangeUserRole;
using InpadStoreServer.UseCases.Role.Commands.CreateRole;
using InpadStoreServer.UseCases.Role.Commands.RemoveUserRole;
using InpadStoreServer.UseCases.Role.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.Role;

/// <summary>
/// Admin controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/role")]
[Produces(MediaTypeNames.Application.Json)]
[Authorize(Roles = nameof(Domain.Enums.Role.Admin))]
[ApiController]
[ApiVersion("1.0")]
public class RoleController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ISender _sender;

    /// <summary>
    /// Ctor.
    /// </summary>
    public RoleController(IMapper mapper, ISender sender)
    {
        _mapper = mapper;
        _sender = sender;
    }

    /// <summary>
    /// Create role
    /// </summary>
    /// <param name="request">Create role request model</param>
    [HttpPost]
    [ProducesResponseType(200)]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IResult> CreateRoleAsync([FromBody] CreateRoleRequest request)
    {
        var command = new CreateRoleCommand(_mapper.Map<CreateRoleModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
            return Results.Ok();

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Change user role
    /// </summary>
    /// <param name="request">User role reuqest model</param>
    [HttpPut("change-user-role")]
    [ProducesResponseType(200)]
    public async Task<IResult> ChangeUserRoleAsync([FromBody] UserRoleRequest request)
    {
        var command = new ChangeUserRoleCommand(_mapper.Map<UserRoleModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);
        
        if (result.IsSuccess)
            return Results.Ok();

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Remove role from user
    /// </summary>
    /// <param name="request">User role request model</param>
    [HttpDelete("remove-role-from-user")]
    [ProducesResponseType(204)]
    public async Task<IResult> RemoveUserRoleAsync([FromBody] UserRoleRequest request)
    {
        var command = new RemoveUserRoleCommand(_mapper.Map<UserRoleModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);
        
        if (result.IsSuccess)
            return Results.NoContent();
        
        return result.ToProblemDetails();
    }
}