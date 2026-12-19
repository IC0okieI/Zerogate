using Zerogate.Data.DTOs;
using Zerogate.Data.Entities;

namespace Zerogate.Data.Interfaces;

public interface IUserRepository
{
    Task<UserDto?> GetUserByUsernameAsync(string username);
    Task<UserDto?> GetUserByIdAsync(Guid userId);
}
