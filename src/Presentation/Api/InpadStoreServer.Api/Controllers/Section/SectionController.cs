using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.Consumer.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.Consumers.Models;
using InpadStoreServer.UseCases.Sections.Commands.CreateSection;
using InpadStoreServer.UseCases.Sections.Commands.DeleteSection;
using InpadStoreServer.UseCases.Sections.Commands.UpdateSection;
using InpadStoreServer.UseCases.Sections.Models;
using InpadStoreServer.UseCases.Sections.Queries.GetSectionsInfo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.Section;

/// <summary>
/// Section controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/sections")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class SectionController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="sender">ISender</param>
    /// <param name="mapper">IMapper</param>
    public SectionController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// Get Section info by subject Id
    /// </summary>
    /// <param name="subjectId">Unique subject id</param>
    /// <returns></returns>
    [HttpGet("{subjectId:guid}")]
    [ProducesResponseType<IEnumerable<SectionInfoModel>>(StatusCodes.Status200OK)]
    public async Task<IResult> GetSections([FromRoute] Guid subjectId)
    {
        var result = await _sender.Send(new GetSectionsInfoQuery(subjectId)).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Create sections endpoint
    /// </summary>
    /// <param name="request">CreateSectionRequest</param>
    /// <returns></returns>
    [HttpPost("")]
    [ProducesResponseType<SectionModel>(StatusCodes.Status200OK)]
    public async Task<IResult> CreateSectionAsync([FromBody] CreateSectionRequest request)
    {
        var model = new CreateSectionModel
        {
            Section = _mapper.Map<SectionModel>(request),
            Consumers = request.Consumers.Select(x => _mapper.Map<CreateConsumerModel>(x)).ToList(),
        };

        var result = await _sender.Send(new CreateSectionCommand(model)).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Update section endpoint
    /// </summary>
    /// <param name="request">UpdateInputDeviceRequest</param>
    [HttpPut("section")]
    [ProducesResponseType<SectionModel>(StatusCodes.Status200OK)]
    public async Task<IResult> UpdateSectionAsync([FromBody] UpdateSectionRequest request)
    {
        var command = new UpdateSectionCommand(_mapper.Map<UpdateSectionModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Delete section endpoint
    /// </summary>
    /// <param name="sectionId">Unique section id</param>
    /// <returns></returns>
    [HttpDelete("{sectionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> DeleteSectionAsync([FromRoute] Guid sectionId)
    {
        var command = new DeleteSectionCommand(sectionId);
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.NoContent();
        }

        return result.ToProblemDetails();
    }
}