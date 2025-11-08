using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.WarmSection.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.WarmSections.Commands.CreateWarmSection;
using InpadStoreServer.UseCases.WarmSections.Commands.DeleteWarmSection;
using InpadStoreServer.UseCases.WarmSections.Commands.UpdateWarmSection;
using InpadStoreServer.UseCases.WarmSections.Models;
using InpadStoreServer.UseCases.WarmSections.Queries.GetWarmSections;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.WarmSection;

/// <summary>
/// Warm section controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/warm-sections")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class WarmSectionController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    /// <summary>
    /// Ctor.
    /// </summary>
    public WarmSectionController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// Get warm sections
    /// </summary>
    /// <param name="warmSubjectId">warmSubjectId</param>
    [HttpGet("{warmSubjectId:guid}")]
    [ProducesResponseType<IEnumerable<WarmSectionInfoModel>>(StatusCodes.Status200OK)]
    public async Task<IResult> GetWarmSectionsAsync([FromRoute] Guid warmSubjectId)
    {
        var result = await _sender.Send(new GetWarmSectionsQuery(warmSubjectId));

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Create warm section
    /// </summary>
    /// <param name="request">CreateWarmSectionRequest</param>
    [HttpPost]
    [ProducesResponseType<WarmSectionModel>(StatusCodes.Status200OK)]
    public async Task<IResult> CreateWarmSectionAsync([FromBody] CreateWarmSectionRequest request)
    {
        var command = new CreateWarmSectionCommand(_mapper.Map<CreateWarmSectionModel>(request));
        var result = await _sender.Send(command);

        return result.IsSuccess 
            ? Results.Ok(result.Value) 
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Update warm section
    /// </summary>
    /// <param name="request">UpdateWarmSectionRequest</param>
    [HttpPut]
    [ProducesResponseType<WarmSectionModel>(StatusCodes.Status200OK)]
    public async Task<IResult> UpdateWarmSectionAsync([FromBody] UpdateWarmSectionRequest request)
    {
        var command = new UpdateWarmSectionCommand(_mapper.Map<UpdateWarmSectionModel>(request));
        var result = await _sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Delete warm section by id
    /// </summary>
    /// <param name="warmSectionId">warmSectionId</param>
    [HttpDelete("{warmSectionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> DeleteWarmSectionAsync(Guid warmSectionId)
    {
        var result = await _sender.Send(new DeleteWarmSectionCommand(warmSectionId));
        
        return result.IsSuccess
            ? Results.NoContent()
            : result.ToProblemDetails();
    }
}