using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Controllers.License.Models;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Licenses.Commands.AddUserLicense;
using InpadStoreServer.UseCases.Licenses.Commands.CancelUserLicense;
using InpadStoreServer.UseCases.Licenses.Models;
using InpadStoreServer.UseCases.Licenses.Queries.GetLicenses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.License;

/// <summary>
/// License controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/license")]
[Produces(MediaTypeNames.Application.Json)]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
[ApiController]
[ApiVersion("1.0")]
public class LicenseController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ISender _sender;

    /// <summary>
    /// Ctor.
    /// </summary>
    public LicenseController(IMapper mapper, ISender sender)
    {
        _mapper = mapper;
        _sender = sender;
    }

    /// <summary>
    /// Get licenses
    /// </summary>
    /// <param name="request">License query request model</param>
    [HttpGet]
    [ProducesResponseType<PagedList<UserLicenseModel>>(200)]
    public async Task<IResult> GetLicensesAsync([FromQuery] LicenseQueryRequest request)
    {
        var query = new GetLicensesQuery(_mapper.Map<LicenseQueryModel>(request));
        var result = await _sender.Send(query).ConfigureAwait(false);
        
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Add license to user
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost("add-user-license")]
    [ProducesResponseType(200)]
    public async Task<IResult> AddUserLicenseAsync([FromBody] LicenseRequest request)
    {
        var command = new AddUserLicenseCommand(_mapper.Map<LicenseModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
            return Results.Ok();

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Remove user license by user email
    /// </summary>
    /// <param name="request">Remove license request model</param>
    [HttpDelete("remove-user-license")]
    [ProducesResponseType(200)]
    public async Task<IResult> RemoveUserLicenseAsync([FromBody] RemoveLicenseRequest request)
    {
        var command = new RemoveUserLicenseCommand(request.Email);
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
            return Results.Ok();
        
        return result.ToProblemDetails();
    }
}