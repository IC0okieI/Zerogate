using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using Zerogate.Core.Interfaces;
using Zerogate.Core.Settings;
using Zerogate.Data.DTOs;

namespace Zerogate.Core.Services;

/// <summary>
/// Service for generating and validating JWT tokens.
/// </summary>
public class JwtService : IJwtService
{
    public const string TokenTypeClaim = "token_type";
    public const string AccessTokenType = "access";
    public const string RefreshTokenType = "refresh";

    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<JwtService> _logger;

    public JwtService(IOptions<JwtSettings> jwtSettings, ILogger<JwtService> logger)
    {
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }


    /// <summary>
    /// Generates an access token for the specified user.
    /// </summary>
    /// <param name="user"></param>
    /// <returns>A JWT access token as a string.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public string GenerateAccessToken(UserDto user)
    {
        _logger.LogInformation("Generating access token for user {UserId}", user.Id);

            var tokenHandler = new JwtSecurityTokenHandler();
            if (string.IsNullOrEmpty(_jwtSettings.Secret))
            {
                throw new InvalidOperationException("JWT Secret key is not configured");
            }
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(TokenTypeClaim, AccessTokenType)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    /// <summary>
    /// Generates a refresh token for the specified user.
    /// </summary>
    /// <param name="user"></param>
    /// <returns>A JWT refresh token as a string.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public string GenerateRefreshToken(UserDto user)
    {
        _logger.LogInformation("Generating refresh token for user {UserId}", user.Id);

            var tokenHandler = new JwtSecurityTokenHandler();
            if (string.IsNullOrEmpty(_jwtSettings.Secret))
            {
                throw new InvalidOperationException("JWT Secret key is not configured");
            }
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(TokenTypeClaim, RefreshTokenType)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    /// <summary>
    /// Validates the specified JWT token and returns the associated claims principal if valid.
    /// </summary>
    /// <param name="token"></param>
    /// <param name="principal"></param>
    /// <returns>True if the token is valid; otherwise, false.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public bool ValidateToken(string token, out ClaimsPrincipal? principal)
    {
        _logger.LogInformation("Validating token");

            principal = null;
            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.MapInboundClaims = false;
            if (string.IsNullOrEmpty(_jwtSettings.Secret))
            {
                throw new InvalidOperationException("JWT Secret key is not configured");
            }
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

        try
        {
            principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validates a refresh token and checks that it is a refresh token.
    /// </summary>
    /// <param name="token"></param>
    /// <param name="principal"></param>
    /// <returns>True if the refresh token is valid; otherwise, false.</returns>
    public bool ValidateRefreshToken(string token, out ClaimsPrincipal? principal)
    {
        if (!ValidateToken(token, out principal))
        {
            return false;
        }

        if (principal?.FindFirst(TokenTypeClaim)?.Value != RefreshTokenType)
        {
            principal = null;
            return false;
        }

        return true;
    }
}