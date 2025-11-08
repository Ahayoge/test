namespace InpadStoreServer.UseCases.Licenses.Models;

public class LicenseQueryModel
{
    public string? Email { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}