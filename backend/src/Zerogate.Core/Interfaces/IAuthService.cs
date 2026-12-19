using Zerogate.Data.DTOs;

namespace Zerogate.Core.Interfaces;

public interface IAuthService
{
    // verify user
    Task<UserDto?> VerifyUserAsync(string username, string password);
    Task<UserDto?> VerifyUserByIdAsync(Guid userId);
}
