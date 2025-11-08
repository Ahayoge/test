using System.Net.Mime;
using Asp.Versioning;
using AutoMapper;
using InpadStoreServer.Api.Configuration.RateLimiting;
using InpadStoreServer.Api.Controllers.Auth.Models;
using InpadStoreServer.Common.Extensions;
using InpadStoreServer.UseCases.Auth.Commands.ForgotPassword;
using InpadStoreServer.UseCases.Auth.Commands.Login;
using InpadStoreServer.UseCases.Auth.Commands.Logout;
using InpadStoreServer.UseCases.Auth.Commands.RegisterUser;
using InpadStoreServer.UseCases.Auth.Commands.ResendEmail;
using InpadStoreServer.UseCases.Auth.Commands.ResetPassword;
using InpadStoreServer.UseCases.Auth.Commands.VerifyEmail;
using InpadStoreServer.UseCases.Auth.Models;
using InpadStoreServer.UseCases.Auth.Queries.Refresh;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace InpadStoreServer.Api.Controllers.Auth;

/// <summary>
/// Auth controller
/// </summary>
/// <response code="400">Bad Request</response>;
/// <response code="401">Unauthorized</response>;
/// <response code="403">Forbidden</response>;
/// <response code="404">Not Found</response>;
/// <response code="409">Conflict</response>;
[Route("api/v{version:apiVersion}/auth")]
[Produces(MediaTypeNames.Application.Json)]
[ApiController]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;
    private const string RefreshCookieKey = "X-Refresh-Token";
    private const string UserIdCookieKey = "X-UserId";

    /// <summary>
    /// Ctor for <see cref="AuthController"/>
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="mapper"></param>
    public AuthController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Register user
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), 200)]
    public async Task<IResult> RegisterAsync([FromBody] RegistrationUserRequest request)
    {
        var command = new RegisterUserCommand(_mapper.Map<RegisterUserModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok();
        }
        
        return result.ToProblemDetails();
    }

    /// <summary>
    /// Login endpoint
    /// </summary>
    /// <param name="request">Login request</param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), 200)]
    public async Task<IResult> LoginAsync([FromBody] LoginRequest request)
    {
        var command = new LoginCommand(_mapper.Map<LoginModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsFailure)
        {
            return result.ToProblemDetails();
        }
        
        SetRefreshToken(result.Value);
        
        return Results.Ok(_mapper.Map<AuthResponse>(result.Value));
    }
    
    /// <summary>
    /// Verify email endpoint
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("verify-email")]
    [ProducesResponseType(200)]
    public async Task<IResult> VerifyEmailAsync([FromQuery] VerifyEmailRequest request)
    {
        var command = new VerifyEmailCommand(_mapper.Map<VerifyEmailModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok();
        }

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Resend email confirmation message endpoint
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("resend-email")]
    [EnableRateLimiting(Policies.Fixed)]
    [ProducesResponseType(200)]
    public async Task<IResult> ResendEmailAsync([FromBody] ResendEmailConfirmationRequest request)
    {
        var command = new ResendEmailCommand(request.Email);
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
        {
            return Results.Ok();
        }

        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Forgot password endpoint
    /// </summary>
    /// <param name="request">ForgotPasswordRequest</param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("password/forgot")]
    [EnableRateLimiting(Policies.Fixed)]
    public async Task<IResult> ForgotPasswordAsync([FromBody] ForgotPasswordRequest request)
    {
        var command = new ForgotPasswordCommand(_mapper.Map<ForgotPasswordModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
            return Results.Ok();

        return result.ToProblemDetails();
    }
    
    /// <summary>
    /// Reset password
    /// </summary>
    /// <param name="request">Reset password request</param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpPost("password/reset")]
    [ProducesResponseType(200)]
    public async Task<IResult> ResetPasswordAsync([FromBody] ResetPasswordRequest request)
    {
        var command = new ResetPasswordCommand(_mapper.Map<ResetPasswordModel>(request));
        var result = await _sender.Send(command).ConfigureAwait(false);

        if (result.IsSuccess)
            return Results.Ok();

        return result.ToProblemDetails();
    }

    /// <summary>
    /// Refresh the access token
    /// </summary>
    /// <returns></returns>
    [HttpGet("refresh")]
    [ProducesResponseType(typeof(AuthResponse), 200)]
    public async Task<IResult> RefreshAsync()
    {
        if (!(Request.Cookies.TryGetValue(RefreshCookieKey, out var refreshToken) 
              && Request.Cookies.TryGetValue(UserIdCookieKey, out var userId)) || string.IsNullOrWhiteSpace(refreshToken))
            return Results.Unauthorized();

        var query = new RefreshTokenQuery(refreshToken, userId);
        var result = await _sender.Send(query).ConfigureAwait(false);
        
        if (result.IsFailure)
        {
            return result.ToProblemDetails();
        }
        
        SetRefreshToken(result.Value);
        
        return Results.Ok(_mapper.Map<AuthResponse>(result.Value));
    }

    /// <summary>
    /// Logout
    /// </summary>
    /// <returns></returns>
    [HttpPost("logout")]
    public async Task<IResult> LogoutAsync()
    {
        if (Request.Cookies.TryGetValue(UserIdCookieKey, out var userId) && !string.IsNullOrWhiteSpace(userId))
        {
            await _sender.Send(new LogoutCommand(userId)).ConfigureAwait(false);
        }
        
        RemoveCookies([RefreshCookieKey, UserIdCookieKey]);

        return Results.Ok();
    }

    private void SetRefreshToken(AuthModel authModel)
    {
        Response.Cookies.Append(RefreshCookieKey, authModel.RefreshToken,
            new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict });
        Response.Cookies.Append(UserIdCookieKey, authModel.User.Id.ToString(),
            new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict });
    }

    private void RemoveCookies(string[] keys)
    {
        foreach (var key in keys)
        {
            if (Request.Cookies.ContainsKey(key))
            {
                Response.Cookies.Delete(key);
            }
        }
    }
}