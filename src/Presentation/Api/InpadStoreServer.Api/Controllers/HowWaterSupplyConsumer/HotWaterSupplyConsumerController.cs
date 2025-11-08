using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.HowWaterSupplyConsumer.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.AddHotWaterSupplyConsumer;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.DeleteHotWaterSupplyConsumer;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Commands.UpdateHotWaterSupplyConsumer;
using InpadStoreServer.UseCases.HotWaterSupplyConsumers.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.HowWaterSupplyConsumer;

/// <summary>
/// Hot water supply consumer controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/hot-water-supply-consumer")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class HotWaterSupplyConsumerController(ISender sender, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Add hot water supply consumer
    /// </summary>
    /// <param name="request">AddHotWaterSupplyConsumerRequest</param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType<HotWaterSupplyConsumerModel>(StatusCodes.Status200OK)]
    public async Task<IResult> AddHotWaterSupplyConsumer([FromBody] AddHotWaterSupplyConsumerRequest request)
    {
        var command = new AddHotWaterSupplyConsumerCommand(mapper.Map<AddHotWaterSupplyConsumerModel>(request));
        var result = await sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }
    
    /// <summary>
    /// Update hot water supply consumer
    /// </summary>
    /// <param name="request">UpdateHotWaterSupplyConsumerRequest</param>
    /// <returns></returns>
    [HttpPut]
    [ProducesResponseType<HotWaterSupplyConsumerModel>(StatusCodes.Status200OK)]
    public async Task<IResult> UpdateHotWaterSupplyConsumer([FromBody] UpdateHotWaterSupplyConsumerRequest request)
    {
        var command = new UpdateHotWaterSupplyConsumerCommand(mapper.Map<UpdateHotWaterSupplyConsumerModel>(request));
        var result = await sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Delete HotWaterSupplyConsumer
    /// </summary>
    /// <param name="id">Consumer id</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> DeleteHotWaterSupplyConsumer([FromRoute] Guid id)
    {
        var result = await sender.Send(new DeleteHotWaterSupplyConsumerCommand(id));
        
        return result.IsSuccess
            ? Results.NoContent()
            : result.ToProblemDetails();
    }
}