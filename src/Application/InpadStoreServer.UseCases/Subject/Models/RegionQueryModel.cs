namespace InpadStoreServer.UseCases.Subject.Models;

/// <summary>
/// Region query request
/// </summary>
public class RegionQueryModel
{
    /// <summary>
    /// Region name
    /// </summary>
    /// <example>Москва</example>
    public string? Name { get; set; }

    /// <summary>
    /// Number of page
    /// </summary>
    /// <example>1</example>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Page size
    /// </summary>
    /// <example>10</example>
    public int PageSize { get; set; } = 10;
}