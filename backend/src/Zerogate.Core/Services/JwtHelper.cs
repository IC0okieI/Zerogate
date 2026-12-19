using System.Security.Cryptography;
using System.Text;


namespace Zerogate.Core.Services;

/// <summary>
/// Helper class for creating and verifying password hashes and refresh token hashes using HMACSHA512 and SHA256 algorithms.
/// </summary>
public static class JwtHelper
{
    /// <summary>
    /// Creates a password hash and salt using HMACSHA512 algorithm.
    /// </summary>
    /// <param name="password"></param>
    /// <param name="passwordHash"></param>
    /// <param name="passwordSalt"></param>
    public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using var hmac = new HMACSHA512();
        passwordSalt = hmac.Key;
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }


    /// <summary>
    /// Verifies a password against a stored hash and salt using HMACSHA512 algorithm.
    /// </summary>
    /// <param name="password"></param>
    /// <param name="storedHash"></param>
    /// <param name="storedSalt"></param>
    /// <returns></returns>
    public static bool VerifyPasswordHash(string password, string storedHash, string storedSalt)
    {
        var passwordHash = Convert.FromBase64String(storedHash);
        var passwordSalt = Convert.FromBase64String(storedSalt);

        using var hmac = new HMACSHA512(passwordSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        for (int i = 0; i < computedHash.Length; i++)
        {
            if (computedHash[i] != passwordHash[i]) return false;
        }

        return true;
    }


    /// <summary>
    /// Creates a refresh token hash using SHA256 algorithm.
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <returns>The hash of the refresh token as a byte array.</returns>
    public static byte[] CreateRefreshTokenHash(string refreshToken)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
    }
}