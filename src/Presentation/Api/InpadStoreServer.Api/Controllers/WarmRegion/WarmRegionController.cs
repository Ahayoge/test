using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.WarmRegion.Models;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.WarmRegions.Commands;
using InpadStoreServer.UseCases.WarmRegions.Models;
using InpadStoreServer.UseCases.WarmRegions.Queries.GetWarmRegions;
using InpadStoreServer.UseCases.WarmRegions.Queries.GetWarmState;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.WarmRegion;

/// <summary>
/// Warm region controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/warm-regions")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class WarmRegionController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    /// <summary>
    /// Ctor.
    /// </summary>
    public WarmRegionController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// Get warm regions
    /// </summary>
    /// <param name="request">WarmRegionQueryRequest</param>
    [HttpGet]
    [ProducesResponseType<PagedList<WarmRegionModel>>(StatusCodes.Status200OK)]
    public async Task<IResult> GetWarmRegionsAsync([FromQuery] WarmRegionQueryRequest request)
    {
        var query = new GetWarmRegionsQuery(_mapper.Map<WarmRegionQueryModel>(request));
        var result = await _sender.Send(query);

        return result.IsSuccess 
            ? Results.Ok(result.Value) 
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Create your own warm region
    /// </summary>
    /// <param name="request">CreateWarmRegionRequest</param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> CreatWarmRegionAsync([FromBody] CreateWarmRegionRequest request)
    {
        var query = new CreateWarmRegionCommand(_mapper.Map<CreateWarmRegionModel>(request));
        var result = await _sender.Send(query);
        
        return result.IsSuccess 
            ? Results.NoContent() 
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Get warm states
    /// </summary>
    /// <param name="request">WarmStateQueryRequest</param>
    /// <returns></returns>
    [HttpGet("state")]
    [ProducesResponseType<PagedList<string>>(StatusCodes.Status200OK)]
    public async Task<IResult> GetStatesAsync([FromQuery] WarmStateQueryRequest request)
    {
        var query = new GetWarmStateQuery(_mapper.Map<WarmStateQueryModel>(request));
        var result = await _sender.Send(query);
        
        return result.IsSuccess 
            ? Results.Ok(result.Value) 
            : result.ToProblemDetails();
    }
}