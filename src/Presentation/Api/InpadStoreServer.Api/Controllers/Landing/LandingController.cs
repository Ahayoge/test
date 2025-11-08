using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Controllers.Landing.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.Domain.Email;
using InpadStoreServer.UseCases.Landing.Commands.Leads;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.Landing;

/// <summary>
/// Landing controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/landing")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[AllowAnonymous]
public class LandingController(ISender sender, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Leads
    /// </summary>
    /// <param name="request">LeadsRequest</param>
    [HttpPost("leads")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IResult> LeadsAsync([FromBody] LeadsRequest request)
    {
        var command = new LeadsCommand(mapper.Map<LeadsModel>(request));
        var result = await sender.Send(command);

        return result.IsSuccess ? Results.Created() : result.ToProblemDetails();
    }
}