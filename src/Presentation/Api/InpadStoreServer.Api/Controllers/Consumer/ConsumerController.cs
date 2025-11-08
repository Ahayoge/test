using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Attributes;
using InpadStoreServer.Api.Controllers.Consumer.Models;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.Consumers.Commands.AddConsumer;
using InpadStoreServer.UseCases.Consumers.Commands.CopyConsumer;
using InpadStoreServer.UseCases.Consumers.Commands.CreateCustomConsumer;
using InpadStoreServer.UseCases.Consumers.Commands.DeleteConsumer;
using InpadStoreServer.UseCases.Consumers.Commands.UpdateConsumer;
using InpadStoreServer.UseCases.Consumers.Models;
using InpadStoreServer.UseCases.Consumers.Queries.GetConsumerById;
using InpadStoreServer.UseCases.Consumers.Queries.GetConsumerGroups;
using InpadStoreServer.UseCases.Consumers.Queries.GetKnownConsumers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InpadStoreServer.Api.Controllers.Consumer;

/// <summary>
/// Consumer controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/consumers")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[License]
public class ConsumerController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="sender">ISender</param>
    /// <param name="mapper">IMapper</param>
    public ConsumerController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    /// <summary>
    /// Get known consumers
    /// </summary>
    /// <returns></returns>
    [HttpGet("known")]
    [ProducesResponseType(typeof(PagedList<KnownConsumerModel>), 200)]
    public async Task<IResult> GetKnownConsumersAsync([FromQuery, Required] Guid subjectId, [FromQuery] QueryRequest request)
    {
        var query = _mapper.Map<QueryModel>(request);
        var result = await _sender.Send(new GetKnownConsumersQuery(subjectId, query)).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Get consumer groups
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet("groups")]
    [ProducesResponseType(typeof(PagedList<ConsumerGroupModel>), 200)]
    public async Task<IResult> GetConsumerGroupsAsync([FromQuery] QueryRequest request)
    {
        var query = _mapper.Map<QueryModel>(request);
        var result = await _sender.Send(new GetConsumerGroupQuery(query)).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Create custom consumer
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost("custom")]
    [ProducesResponseType(200)]
    public async Task<IResult> CreateCustomConsumerAsync([FromBody] CreateCustomConsumerRequest request)
    {
        var command = new CreateCustomConsumerCommand(_mapper.Map<CustomConsumerModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok();
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Get consumer by id
    /// </summary>
    /// <param name="consumerId">Unique consumer id</param>
    [HttpGet("{consumerId:guid}")]
    [ProducesResponseType<ConsumerModel>(200)]
    public async Task<IResult> GetConsumerByIdAsync([FromRoute] Guid consumerId)
    {
        var result = await _sender.Send(new GetConsumerByIdQuery(consumerId)).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Create consumer endpoint
    /// </summary>
    /// <param name="request">CreateConsumerRequest</param>
    [HttpPost]
    [ProducesResponseType(typeof(ConsumerModel), 200)]
    public async Task<IResult> CreateConsumerAsync([FromBody] CreateConsumerRequest request)
    {
        var command = new AddConsumerCommand(_mapper.Map<CreateConsumerModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Copy consumer endpoint
    /// </summary>
    /// <param name="request">CopyConsumerModel</param>
    [HttpPost("copy")]
    [ProducesResponseType<ConsumerModel>(200)]
    public async Task<IResult> CopyConsumerAsync([FromBody] CopyConsumerRequest request)
    {
        var command = new CopyConsumerCommand(_mapper.Map<CopyConsumerModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }
        
        return result.ToProblemDetails();
    }

    /// <summary>
    /// Update consumer endpoint
    /// </summary>
    /// <param name="request">UpdateConsumerModel</param>
    [HttpPut]
    [ProducesResponseType(typeof(ConsumerModel), 200)]
    public async Task<IResult> UpdateConsumerAsync([FromBody] UpdateConsumerRequest request)
    {
        var command = new UpdateConsumerCommand(_mapper.Map<UpdateConsumerModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Delete consumer by id endpoint
    /// </summary>
    /// <param name="consumerId">Unique consumer id</param>
    /// <returns></returns>
    [HttpDelete("{consumerId:guid}")]
    [ProducesResponseType(204)]
    public async Task<IResult> DeleteConsumerAsync([FromRoute] Guid consumerId)
    {
        var result = await _sender.Send(new DeleteConsumerCommand(consumerId)).ConfigureAwait(false);
        
        if (result.IsSuccess)
        {
            return Results.Created();
        }

        return result.ToProblemDetails();
    }
}