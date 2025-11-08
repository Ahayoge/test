using InpadStoreServer.Application.Shared;

namespace InpadStoreServer.UseCases.Auth.Models;

public class AuthModel
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public required UserAccountModel User { get; set; }
}