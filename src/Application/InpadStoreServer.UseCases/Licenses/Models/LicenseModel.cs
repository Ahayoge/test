using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.UseCases.Licenses.Models;

public class LicenseModel
{
    public required string Email { get; init; }
    public required LicenseType LicenseType { get; init; }
}