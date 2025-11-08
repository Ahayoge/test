using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.Subject.Models;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.Sections.Models;
using InpadStoreServer.UseCases.Sections.Queries.GetSections;
using InpadStoreServer.UseCases.Subject.Commands.Calculate;
using InpadStoreServer.UseCases.Subject.Commands.CreateSubject;
using InpadStoreServer.UseCases.Subject.Commands.DeleteSubject;
using InpadStoreServer.UseCases.Subject.Commands.Report;
using InpadStoreServer.UseCases.Subject.Commands.UpdateSubject;
using InpadStoreServer.UseCases.Subject.Models;
using InpadStoreServer.UseCases.Subject.Queries.GetRegions;
using InpadStoreServer.UseCases.Subject.Queries.GetSubjectById;
using InpadStoreServer.UseCases.Subject.Queries.GetSubjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.Subject;

/// <summary>
/// Subject controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/subjects")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class SubjectController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    /// <summary>
    /// Ctor for <see cref="SubjectController"/>
    /// </summary>
    /// <param name="sender">ISender</param>
    /// <param name="mapper">IMapper</param>
    public SubjectController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// Get user subjects
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SubjectModel>), 200)]
    public async Task<IResult> GetSubjectsAsync()
    {
        var query = new GetSubjectsQuery();
        var result = await _sender.Send(query).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Get all sections by subject id
    /// </summary>
    /// <param name="subjectId">Unique subject id</param>
    [HttpGet("sections/{subjectId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<SectionModel>), 200)]
    public async Task<IResult> GetSections([FromRoute] Guid subjectId)
    {
        var result = await _sender.Send(new GetSectionsQuery(subjectId)).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Get subject by id
    /// </summary>
    /// <param name="subjectId">Unique subject id</param>
    /// <returns></returns>
    [HttpGet("{subjectId:guid}")]
    [ProducesResponseType(typeof(SubjectModel), 200)]
    public async Task<IResult> GetSubjectByIdAsync([FromRoute] Guid subjectId)
    {
        var query = new GetSubjectByIdQuery(subjectId);
        var result = await _sender.Send(query).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Get regions endpoint
    /// </summary>
    /// <param name="request">Region query params</param>
    /// <returns></returns>
    [HttpGet("regions")]
    [ProducesResponseType(typeof(PagedList<RegionModel>), 200)]
    public async Task<IResult> GetRegionsAsync([FromQuery] RegionQueryRequest request)
    {
        var query = new GetRegionsQuery(_mapper.Map<RegionQueryModel>(request));
        var result = await _sender.Send(query).ConfigureAwait(false);

        return result.IsSuccess 
            ? Results.Ok(result.Value) 
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Create subject endpoint
    /// </summary>
    /// <param name="request">Create Subject request</param>
    [HttpPost]
    [ProducesResponseType(typeof(SubjectModel), 200)]
    public async Task<IResult> CreateAsync([FromBody] CreateSubjectRequest request)
    {
        var command = new CreateSubjectCommand(_mapper.Map<CreateSubjectModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Get calculation model
    /// </summary>
    [HttpPost("calculate/{subjectId:guid}")]
    [ProducesResponseType(typeof(CalculationInfo), 200)]
    public async Task<IResult> CalculateAsync([FromRoute] Guid subjectId)
    {
        var command = new CalculateCommand(subjectId);
        var result = await _sender.Send(command).ConfigureAwait(false);
        
        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }
        
        return result.ToProblemDetails(); 
    }

    /// <summary>
    /// Download report only excel
    /// </summary>
    /// <param name="subjectId">Unique subject id</param>
    /// <returns></returns>
    [HttpGet("report/{subjectId:guid}")]
    [ProducesResponseType(typeof(File), 200)]
    public async Task<IResult> GetReport([FromRoute] Guid subjectId)
    {
        var result = await _sender.Send(new ReportCommand(subjectId)).ConfigureAwait(false);

        if (result is { IsSuccess: true, Value: not null })
        {
            var file = result.Value;
            return Results.File(file.FileContents, file.ContentType);
        }
            
        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Update subject endpoint
    /// </summary>
    /// <param name="request">Subject request</param>
    /// <returns></returns>
    [HttpPut]
    [ProducesResponseType(typeof(SubjectModel), 200)]
    public async Task<IResult> UpdateAsync([FromBody] SubjectRequest request)
    {
        var command = new UpdateSubjectCommand(_mapper.Map<UpdateSubjectModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Delete subject endpoint
    /// </summary>
    /// <param name="subjectId">Unique subject id</param>
    /// <returns></returns>
    [HttpDelete("{subjectId:guid}")]
    public async Task<IResult> DeleteAsync([FromRoute] Guid subjectId)
    {
        var command = new DeleteSubjectCommand(subjectId);
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok();
        }

        return result.ToProblemDetails();
    }
}