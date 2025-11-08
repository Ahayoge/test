using AutoMapper;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.Auth.Models;

namespace InpadStoreServer.Api.Controllers.Auth.Models;

/// <summary>
/// Auth response
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// Access token
    /// </summary>
    public required string AccessToken { get; set; }
    
    /// <summary>
    /// User model
    /// </summary>
    public required UserAccountModel User { get; set; }
}

/// <summary>
/// Mapping rules for <see cref="AuthModel"/>
/// </summary>
public class AuthResponseProfile : Profile
{
    /// <summary>
    /// Ctor for <see cref="AuthResponseProfile"/>
    /// </summary>
    public AuthResponseProfile()
    {
        CreateMap<AuthModel, AuthResponse>();
    }
}