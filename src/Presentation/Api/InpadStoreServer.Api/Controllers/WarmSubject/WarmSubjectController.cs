using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.WarmSubject.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.WarmSubjects.Commands.CreateWarmSubject;
using InpadStoreServer.UseCases.WarmSubjects.Commands.DeleteWarmSubject;
using InpadStoreServer.UseCases.WarmSubjects.Commands.UpdateWarmSubject;
using InpadStoreServer.UseCases.WarmSubjects.Models;
using InpadStoreServer.UseCases.WarmSubjects.Queries.GetWarmSubject;
using InpadStoreServer.UseCases.WarmSubjects.Queries.GetWarmSubjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.WarmSubject;

/// <summary>
/// Warm subjects controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/warm-subjects")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class WarmSubjectController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    /// <summary>
    /// Ctor.
    /// </summary>
    public WarmSubjectController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// Get user warm subjects
    /// </summary>
    [HttpGet]
    [ProducesResponseType<List<WarmSubjectModel>>(StatusCodes.Status200OK)]
    public async Task<IResult> GetWarmSubjectsAsync()
    {
        var query = new GetWarmSubjectsQuery();
        var result  = await _sender.Send(query);
        
        return result.IsSuccess 
            ? Results.Ok(result.Value) 
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Get WarmSectionModel
    /// </summary>
    /// <param name="id">Id</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<WarmSubjectModel>(StatusCodes.Status200OK)]
    public async Task<IResult> GetWarmSectionByIdAsync([FromRoute] Guid id)
    {
        var result  = await _sender.Send(new GetWarmSubjectByIdQuery(id));
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Create warm subject
    /// </summary>
    /// <param name="request">CreateWarmSubjectRequest</param>
    [HttpPost]
    [ProducesResponseType<WarmSubjectModel>(StatusCodes.Status200OK)]
    public async Task<IResult> CreateWarmSubjectAsync([FromBody] CreateWarmSubjectRequest request)
    {
        var command = new CreateWarmSubjectCommand(_mapper.Map<CreateWarmSubjectModel>(request));
        var result = await _sender.Send(command);

        return result.IsSuccess 
            ? Results.Ok(result.Value) 
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Update warm subject
    /// </summary>
    /// <param name="request">UpdateWarmSubjectRequest</param>
    [HttpPut]
    [ProducesResponseType<WarmSubjectModel>(StatusCodes.Status200OK)]
    public async Task<IResult> UpdateWarmSubjectAsync([FromBody] UpdateWarmSubjectRequest request)
    {
        var command = new UpdateWarmSubjectCommand(_mapper.Map<UpdateWarmSubjectModel>(request));
        var result = await _sender.Send(command);
        
        return result.IsSuccess 
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Delete warm subject
    /// </summary>
    /// <param name="warmSubjectId">warmSubjectId</param>
    [HttpDelete("{warmSubjectId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> DeleteWarmSubjectAsync(Guid warmSubjectId)
    {
        var result = await _sender.Send(new DeleteWarmSubjectCommand(warmSubjectId));
        
        return result.IsSuccess
            ? Results.NoContent()
            : result.ToProblemDetails();
    }
}