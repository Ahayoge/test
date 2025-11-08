using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Providers;
using InpadStoreServer.Services.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace InpadStoreServer.Api.Authentication;

/// <summary>
/// Jwt provider
/// </summary>
public class JwtProvider(JwtSettings jwtSettings, UserManager<User> userManager) : IJwtProvider
{
    /// <summary>
    /// Generating jwt token
    /// </summary>
    /// <param name="user"></param>
    /// <returns>New jwt bearer token</returns>
    public async Task<string> GenerateAccessToken(User user)
    {
        var claims = new Claim[]
        {
            new (JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new (JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new (JwtRegisteredClaimNames.Name, user.Name ?? string.Empty),
            new ("surname", user.Surname ?? string.Empty),
        };
        
        var claimsIdentity = new ClaimsIdentity(claims);
        await AddRoleClaims(user, claimsIdentity);
        AddLicenseType(user, claimsIdentity);
        
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            jwtSettings.Issuer,
            jwtSettings.Audience,
            claimsIdentity.Claims,
            null,
            DateTime.Now.AddDays(jwtSettings.AccessTokenExpiryDurationDays),
            signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task AddRoleClaims(User user, ClaimsIdentity claimsIdentity)
    {
        var roles = await userManager.GetRolesAsync(user);
        if (roles.Count > 0)
            claimsIdentity.AddClaim(new Claim("role", roles.First()));
    }

    private void AddLicenseType(User user, ClaimsIdentity claimsIdentity)
    {
        if (user.License is not null)
            claimsIdentity.AddClaim(new Claim("licenseType", user.License.LicenseType.ToString()));
    }

    /// <summary>
    /// Generate refresh token
    /// </summary>
    /// <returns>The random refresh token</returns>
    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}