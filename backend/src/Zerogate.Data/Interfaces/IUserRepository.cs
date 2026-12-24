using Zerogate.Data.DTOs;
using Zerogate.Data.Entities;

namespace Zerogate.Data.Interfaces;

public interface IUserRepository
{
    Task<UserDto?> GetUserByUsernameAsync(string username);
    Task<UserDto?> GetUserByIdAsync(Guid userId);
    Task<UserDto?> CreateUserAsync(string username, string passwordHash, string passwordSalt);
    Task<IEnumerable<UserRoleDto>> GetUserRolesAsync(Guid userId);
    Task<IEnumerable<RoleDto>> GetAllRolesAsync();
}
