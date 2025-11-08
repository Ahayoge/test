using InpadStoreServer.Application.Shared;

namespace InpadStoreServer.UseCases.Licenses.Models;

public class UserLicenseModel
{
    public required string Email { get; set; }
    public LicenseInfoModel? LicenseInfo { get; set; }
    public string Role { get; set; } = string.Empty;
}