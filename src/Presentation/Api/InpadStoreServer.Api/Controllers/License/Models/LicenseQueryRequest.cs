using AutoMapper;
using InpadStoreServer.UseCases.Licenses.Models;

namespace InpadStoreServer.Api.Controllers.License.Models;

/// <summary>
/// License query request
/// </summary>
public class LicenseQueryRequest
{
    /// <summary>
    /// Email
    /// </summary>
    public string? Email { get; init; }
    
    /// <summary>
    /// Number of page
    /// </summary>
    /// <example>1</example>
    public int Page { get; init; } = 1;

    /// <summary>
    /// Page size
    /// </summary>
    /// <example>10</example>
    public int PageSize { get; init; } = 10;
}

/// <inheritdoc />
public class LicenseQueryRequestProfile : Profile
{
    /// <summary>
    /// Ctor.
    /// </summary>
    public LicenseQueryRequestProfile()
    {
        CreateMap<LicenseQueryRequest, LicenseQueryModel>();
    }
}