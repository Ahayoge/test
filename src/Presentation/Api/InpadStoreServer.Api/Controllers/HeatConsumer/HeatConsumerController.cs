using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.HeatConsumer.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.HeatConsumers.Commands.AddHeatConsumer;
using InpadStoreServer.UseCases.HeatConsumers.Commands.DeleteHeatConsumer;
using InpadStoreServer.UseCases.HeatConsumers.Commands.UpdateHeatConsumer;
using InpadStoreServer.UseCases.HeatConsumers.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.HeatConsumer;

/// <summary>
/// Heat consumer controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/heat-consumer")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class HeatConsumerController(ISender sender, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Add HeatConsumer
    /// </summary>
    /// <param name="request">AddHeatConsumerRequest</param>
    [HttpPost]
    [ProducesResponseType<HeatConsumerModel>(StatusCodes.Status200OK)]
    public async Task<IResult> AddHeatConsumer([FromBody] AddHeatConsumerRequest request)
    {
        var command = new AddHeatConsumerCommand(mapper.Map<AddHeatConsumerModel>(request));
        var result = await sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }
    
    /// <summary>
    /// Update HeatConsumer
    /// </summary>
    /// <param name="request">AddHeatConsumerRequest</param>
    [HttpPut]
    [ProducesResponseType<HeatConsumerModel>(StatusCodes.Status200OK)]
    public async Task<IResult> UpdateHeatConsumer([FromBody] UpdateHeatConsumerRequest request)
    {
        var command = new UpdateHeatConsumerCommand(mapper.Map<UpdateHeatConsumerModel>(request));
        var result = await sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Delete HeatConsumer
    /// </summary>
    /// <param name="id">Consumer Id</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> DeleteHeatConsumer([FromRoute] Guid id)
    {
        var result = await sender.Send(new DeleteHeatConsumerCommand(id));
        
        return result.IsSuccess
            ? Results.NoContent()
            : result.ToProblemDetails();
    }
}