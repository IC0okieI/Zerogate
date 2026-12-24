using Microsoft.EntityFrameworkCore;
using Zerogate.Data.DTOs;
using Zerogate.Data.Entities;
using Zerogate.Data.EntityFramework;
using Zerogate.Data.Interfaces;

namespace Zerogate.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserDto?> GetUserByUsernameAsync(string username)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null) return null;

        return user.ToDto();
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return null;

        return user.ToDto();
    }

    public async Task<IEnumerable<UserRoleDto>> GetUserRolesAsync(Guid userId)
    {
        var roles = await _context.UserRoles
            .AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Include(ur => ur.Role)
            .Include(ur => ur.User)
            .ToListAsync();

        return roles.ToDtoList();
    }

    public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
    {
        var roles = await _context.Roles
            .AsNoTracking()
            .ToListAsync();

        return roles.ToDtoList();
    }

    public async Task<UserDto?> CreateUserAsync(string username, string passwordHash, string passwordSalt)
    {
        var existingUser = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);

        if (existingUser != null) return null;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
        };

        _context.Users.Add(user);

        // assign the default user role when it exists
        var defaultRole = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == RoleNames.User);
        if (defaultRole != null)
        {
            _context.UserRoles.Add(new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                RoleId = defaultRole.Id,
                AssignedAt = DateTime.UtcNow,
            });
        }

        await _context.SaveChangesAsync();

        return user.ToDto();
    }
}
