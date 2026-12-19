using System.Security.Claims;
using Zerogate.Data.DTOs;

namespace Zerogate.Core.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(UserDto user);
        string GenerateRefreshToken(UserDto user);
        bool ValidateToken(string token, out ClaimsPrincipal? claimsPrincipal);
        bool ValidateRefreshToken(string token, out ClaimsPrincipal? claimsPrincipal);
    }
}