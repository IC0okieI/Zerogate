using Microsoft.Extensions.Logging;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;

namespace Zerogate.Core.Services;

/// <summary>
/// Service for user authentication and verification.
/// </summary>
public class AuthService : IAuthService
{
    private readonly ILogger<AuthService> _logger;
    private readonly IUserRepository _userRepository;

    public AuthService(
        ILogger<AuthService> logger,
        IUserRepository userRepository)
    {
        _logger = logger;
        _userRepository = userRepository;
    }

    /// <summary>
    /// Verifies the user credentials and returns the corresponding UserDto if valid.
    /// </summary>
    /// <param name="username"></param>
    /// <param name="password"></param>
    /// <returns>A UserDto if the credentials are valid; otherwise, null.</returns>
    public async Task<UserDto?> VerifyUserAsync(string username, string password)
    {
        var user = await _userRepository.GetUserByUsernameAsync(username);
        if (user == null)
        {
            _logger.LogWarning("Login failed: No user found with username {Username}", username);
            return null;
        }

        if (!JwtHelper.VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt))
        {
            _logger.LogWarning("Login failed: Incorrect password for username {Username}", username);
            return null;
        }

        return user;
    }

    /// <summary>
    /// Verifies the user by their unique identifier and returns the corresponding UserDto if found.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns>A UserDto if the user is found; otherwise, null.</returns>
    public async Task<UserDto?> VerifyUserByIdAsync(Guid userId)
    {
        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null)
        {
            _logger.LogWarning("No user found with ID {UserId}", userId);
            return null;
        }

        return user;
    }
}
