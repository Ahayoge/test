using AutoMapper;
using InpadStoreServer.Application.Shared;

namespace InpadStoreServer.Api.Controllers.Consumer.Models;

/// <summary>
/// Query request
/// </summary>
public class QueryRequest
{
    /// <summary>
    /// Name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Page number
    /// </summary>
    /// <example>1</example>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Page size
    /// </summary>
    /// <example>10</example>
    public int PageSize { get; set; } = 10;
}

/// <summary>
/// Mapping rules for <see cref="QueryRequest"/>
/// </summary>
public class QueryRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public QueryRequestProfile()
    {
        CreateMap<QueryRequest, QueryModel>();
    }
}