namespace InpadStoreServer.Api.Controllers.Auth.Models;

/// <summary>
/// Token result
/// </summary>
public class TokenResult
{
    /// <summary>
    /// Access token
    /// </summary>
    public required string AccessToken { get; set; }
}