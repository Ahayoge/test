using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.VentilationConsumer.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.VentilationConsumers.Commands.AddVentilationConsumer;
using InpadStoreServer.UseCases.VentilationConsumers.Commands.DeleteVentilationConsumer;
using InpadStoreServer.UseCases.VentilationConsumers.Commands.UpdateVentilationConsumer;
using InpadStoreServer.UseCases.VentilationConsumers.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.VentilationConsumer;

/// <summary>
/// Ventilation consumer controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/ventilation-consumer")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class VentilationConsumerController(ISender sender, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Add VentilationConsumer
    /// </summary>
    /// <param name="request">AddHeatConsumerRequest</param>
    [HttpPost]
    [ProducesResponseType<VentilationConsumerModel>(StatusCodes.Status200OK)]
    public async Task<IResult> AddVentilationConsumer([FromBody] AddVentilationConsumerRequest request)
    {
        var command = new AddVentilationConsumerCommand(mapper.Map<AddVentilationConsumerModel>(request));
        var result = await sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }
    
    /// <summary>
    /// Update VentilationConsumer
    /// </summary>
    /// <param name="request">AddHeatConsumerRequest</param>
    [HttpPut]
    [ProducesResponseType<VentilationConsumerModel>(StatusCodes.Status200OK)]
    public async Task<IResult> AddVentilationConsumer([FromBody] UpdateVentilationConsumerRequest request)
    {
        var command = new UpdateVentilationConsumerCommand(mapper.Map<UpdateVentilationConsumerModel>(request));
        var result = await sender.Send(command);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.ToProblemDetails();
    }

    /// <summary>
    /// Delete VentilationConsumer
    /// </summary>
    /// <param name="id">Consumer Id</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IResult> DeleteVentilationConsumer([FromRoute] Guid id)
    {
        var result = await sender.Send(new DeleteVentilationConsumerCommand(id));
        
        return result.IsSuccess
            ? Results.NoContent()
            : result.ToProblemDetails();
    }
}