using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Controllers.Account.Models;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.Account.Commands.ChangePassword;
using InpadStoreServer.UseCases.Account.Commands.UpdateUserInfo;
using InpadStoreServer.UseCases.Account.Models;
using InpadStoreServer.UseCases.Account.Queries.GetUserInfo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.Account;

/// <summary>
/// Auth controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/account")]
[Produces(MediaTypeNames.Application.Json)]
[Authorize]
[ApiController]
[ApiVersion("1.0")]
public class AccountController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ISender _sender;

    /// <summary>
    /// Ctor for <see cref="AccountController"/>
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="sender"></param>
    public AccountController(IMapper mapper, ISender sender)
    {
        _mapper = mapper;
        _sender = sender;
    }

    /// <summary>
    /// Get user account info
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(UserAccountModel), 200)]
    public async Task<IResult> GetUserInfoAsync()
    {
        var query = new GetUserInfoQuery();
        var result = await _sender.Send(query).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Update user account info
    /// </summary>
    /// <param name="request">Update User Account Info request</param>
    [HttpPut]
    [ProducesResponseType(204)]
    public async Task<IResult> UpdateUserInfo([FromBody] UpdateUserAccountInfoRequest request)
    {
        var command = new UpdateUserInfoCommand(_mapper.Map<UpdateUserAccountInfoModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.NoContent();
        }
        
        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Change password
    /// </summary>
    /// <param name="request">Change password request</param>
    /// <returns></returns>
    [HttpPut("password/change")]
    [ProducesResponseType(204)]
    public async Task<IResult> ChangePasswordAsync([FromBody] ChangePasswordRequest request)
    {
        var command = new ChangePasswordCommand(_mapper.Map<ChangePasswordModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);
        
        if (result.IsSuccess)
        {
            return Results.NoContent();
        }
        
        return result.ToProblemDetails();
    }
}