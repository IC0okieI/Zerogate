using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Zerogate.Data.Entities;
using Zerogate.Data.EntityFramework;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.Data.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PermissionRepository> _logger;

    public PermissionRepository(ApplicationDbContext context, ILogger<PermissionRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    // getter
    public async Task<Permission?> GetPermissionByTypeAsync(PermissionType permissionType)
    {
        return await _context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Name == permissionType.Name);
    }

    public async Task<List<Permission>> GetAllPermissionsAsync()
    {
        return await _context.Permissions
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<RolePermission>> GetAllRolePermissionsAsync(Guid roleId)
    {
        return await _context.RolePermissions
            .AsNoTracking()
            .Include(rp => rp.Permission)
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();
    }

    public async Task<List<UserPermission>> GetAllUserPermissionsAsync(Guid userId)
    {
        return await _context.UserPermissions
            .AsNoTracking()
            .Include(up => up.Permission)
            .Where(up => up.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<RoleEntityPermission>> GetAllRoleEntityPermissionsAsync(Guid roleId)
    {
        return await _context.RoleEntityPermissions
            .AsNoTracking()
            .Include(rep => rep.Permission)
            .Where(rep => rep.RoleId == roleId)
            .ToListAsync();
    }

    public async Task<List<UserEntityPermission>> GetAllUserEntityPermissionsAsync(Guid userId)
    {
        return await _context.UserEntityPermissions
            .AsNoTracking()
            .Include(uep => uep.Permission)
            .Where(uep => uep.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<Permission>> GetPermissionsByUserIdAsync(Guid userId)
    {
        return await _context.Permissions
            .AsNoTracking()
            .Where(p =>
                _context.UserPermissions.Any(up => up.UserId == userId && up.PermissionId == p.Id) ||
                _context.RolePermissions.Any(rp =>
                    rp.PermissionId == p.Id &&
                    _context.UserRoles.Any(ur => ur.UserId == userId && ur.RoleId == rp.RoleId)))
            .ToListAsync();
    }

    public async Task<List<Permission>> GetPermissionsByRoleIdAsync(Guid roleId)
    {
        return await _context.RolePermissions
            .AsNoTracking()
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.Permission)
            .ToListAsync();
    }

    public async Task<List<Permission>> GetUserPermissionsByUserIdAsync(Guid userId)
    {
        return await _context.UserPermissions
            .AsNoTracking()
            .Where(up => up.UserId == userId)
            .Select(up => up.Permission)
            .ToListAsync();
    }

    public async Task<List<RoleEntityPermission>> GetRoleEntityPermissionsByRoleIdAsync(Guid roleId)
    {
        return await GetAllRoleEntityPermissionsAsync(roleId);
    }

    public async Task<List<UserEntityPermission>> GetUserEntityPermissionsByUserIdAsync(Guid userId)
    {
        return await GetAllUserEntityPermissionsAsync(userId);
    }

    public async Task<List<Guid>> GetRoleIdsByUserIdAsync(Guid userId)
    {
        return await _context.UserRoles
            .AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();
    }

    // setter
    public async Task SetUserPermissionAsync(Guid userId, string permissionName, bool isSet)
    {
        var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName)
            ?? throw new InvalidOperationException($"Permission '{permissionName}' was not found.");

        var existing = await _context.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permission.Id);

        if (isSet && existing is null)
        {
            _context.UserPermissions.Add(new UserPermission
            {
                UserId = userId,
                PermissionId = permission.Id
            });
            await _context.SaveChangesAsync();
            _logger.LogInformation("Granted permission '{PermissionName}' to user {UserId}.", permissionName, userId);
        }
        else if (!isSet && existing is not null)
        {
            _context.UserPermissions.Remove(existing);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Revoked permission '{PermissionName}' from user {UserId}.", permissionName, userId);
        }
    }

    public async Task SetRolePermissionAsync(Guid roleId, string permissionName, bool isSet)
    {
        var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName)
            ?? throw new InvalidOperationException($"Permission '{permissionName}' was not found.");

        var existing = await _context.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permission.Id);

        if (isSet && existing is null)
        {
            _context.RolePermissions.Add(new RolePermission
            {
                RoleId = roleId,
                PermissionId = permission.Id
            });
            await _context.SaveChangesAsync();
            _logger.LogInformation("Granted permission '{PermissionName}' to role {RoleId}.", permissionName, roleId);
        }
        else if (!isSet && existing is not null)
        {
            _context.RolePermissions.Remove(existing);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Revoked permission '{PermissionName}' from role {RoleId}.", permissionName, roleId);
        }
    }

    public async Task SetRoleEntityPermissionAsync(Guid roleId, string permissionName, Guid entityId,
        string entityType, bool isSet)
    {
        var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName)
            ?? throw new InvalidOperationException($"Permission '{permissionName}' was not found.");

        var existing = await _context.RoleEntityPermissions
            .FirstOrDefaultAsync(rep =>
                rep.RoleId == roleId &&
                rep.PermissionId == permission.Id &&
                rep.EntityId == entityId &&
                rep.EntityType == entityType);

        if (isSet && existing is null)
        {
            _context.RoleEntityPermissions.Add(new RoleEntityPermission
            {
                RoleId = roleId,
                PermissionId = permission.Id,
                EntityId = entityId,
                EntityType = entityType
            });
            await _context.SaveChangesAsync();
            _logger.LogInformation(
                "Granted permission '{PermissionName}' on {EntityType} {EntityId} to role {RoleId}.",
                permissionName, entityType, entityId, roleId);
        }
        else if (!isSet && existing is not null)
        {
            _context.RoleEntityPermissions.Remove(existing);
            await _context.SaveChangesAsync();
            _logger.LogInformation(
                "Revoked permission '{PermissionName}' on {EntityType} {EntityId} from role {RoleId}.",
                permissionName, entityType, entityId, roleId);
        }
    }

    public async Task SetUserEntityPermissionAsync(Guid userId, string permissionName, Guid entityId,
        string entityType, bool isSet)
    {
        var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName)
            ?? throw new InvalidOperationException($"Permission '{permissionName}' was not found.");

        var existing = await _context.UserEntityPermissions
            .FirstOrDefaultAsync(uep =>
                uep.UserId == userId &&
                uep.PermissionId == permission.Id &&
                uep.EntityId == entityId &&
                uep.EntityType == entityType);

        if (isSet && existing is null)
        {
            _context.UserEntityPermissions.Add(new UserEntityPermission
            {
                UserId = userId,
                PermissionId = permission.Id,
                EntityId = entityId,
                EntityType = entityType
            });
            await _context.SaveChangesAsync();
            _logger.LogInformation(
                "Granted permission '{PermissionName}' on {EntityType} {EntityId} to user {UserId}.",
                permissionName, entityType, entityId, userId);
        }
        else if (!isSet && existing is not null)
        {
            _context.UserEntityPermissions.Remove(existing);
            await _context.SaveChangesAsync();
            _logger.LogInformation(
                "Revoked permission '{PermissionName}' on {EntityType} {EntityId} from user {UserId}.",
                permissionName, entityType, entityId, userId);
        }
    }

    public async Task<bool> GrantPermissionToUserAsync(Guid userId, Guid permissionId)
    {
        var exists = await _context.UserPermissions
            .AnyAsync(up => up.UserId == userId && up.PermissionId == permissionId);
        if (exists)
            return false;

        _context.UserPermissions.Add(new UserPermission
        {
            UserId = userId,
            PermissionId = permissionId
        });
        await _context.SaveChangesAsync();
        _logger.LogInformation("Granted permission {PermissionId} to user {UserId}.", permissionId, userId);
        return true;
    }

    public async Task<bool> RevokePermissionFromUserAsync(Guid userId, Guid permissionId)
    {
        var existing = await _context.UserPermissions
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId);
        if (existing is null)
            return false;

        _context.UserPermissions.Remove(existing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Revoked permission {PermissionId} from user {UserId}.", permissionId, userId);
        return true;
    }

    public async Task<bool> GrantPermissionToRoleAsync(Guid roleId, Guid permissionId)
    {
        var exists = await _context.RolePermissions
            .AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
        if (exists)
            return false;

        _context.RolePermissions.Add(new RolePermission
        {
            RoleId = roleId,
            PermissionId = permissionId
        });
        await _context.SaveChangesAsync();
        _logger.LogInformation("Granted permission {PermissionId} to role {RoleId}.", permissionId, roleId);
        return true;
    }

    public async Task<bool> RevokePermissionFromRoleAsync(Guid roleId, Guid permissionId)
    {
        var existing = await _context.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
        if (existing is null)
            return false;

        _context.RolePermissions.Remove(existing);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Revoked permission {PermissionId} from role {RoleId}.", permissionId, roleId);
        return true;
    }

    public async Task<bool> GrantEntityPermissionToRoleAsync(Guid roleId, Guid permissionId, Guid entityId,
        string entityType)
    {
        var exists = await _context.RoleEntityPermissions.AnyAsync(rep =>
            rep.RoleId == roleId &&
            rep.PermissionId == permissionId &&
            rep.EntityId == entityId &&
            rep.EntityType == entityType);
        if (exists)
            return false;

        _context.RoleEntityPermissions.Add(new RoleEntityPermission
        {
            RoleId = roleId,
            PermissionId = permissionId,
            EntityId = entityId,
            EntityType = entityType
        });
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Granted permission {PermissionId} on {EntityType} {EntityId} to role {RoleId}.",
            permissionId, entityType, entityId, roleId);
        return true;
    }

    public async Task<bool> RevokeEntityPermissionFromRoleAsync(Guid roleId, Guid permissionId, Guid entityId,
        string entityType)
    {
        var existing = await _context.RoleEntityPermissions.FirstOrDefaultAsync(rep =>
            rep.RoleId == roleId &&
            rep.PermissionId == permissionId &&
            rep.EntityId == entityId &&
            rep.EntityType == entityType);
        if (existing is null)
            return false;

        _context.RoleEntityPermissions.Remove(existing);
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Revoked permission {PermissionId} on {EntityType} {EntityId} from role {RoleId}.",
            permissionId, entityType, entityId, roleId);
        return true;
    }

    public async Task<bool> GrantEntityPermissionToUserAsync(Guid userId, Guid permissionId, Guid entityId,
        string entityType)
    {
        var exists = await _context.UserEntityPermissions.AnyAsync(uep =>
            uep.UserId == userId &&
            uep.PermissionId == permissionId &&
            uep.EntityId == entityId &&
            uep.EntityType == entityType);
        if (exists)
            return false;

        _context.UserEntityPermissions.Add(new UserEntityPermission
        {
            UserId = userId,
            PermissionId = permissionId,
            EntityId = entityId,
            EntityType = entityType
        });
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Granted permission {PermissionId} on {EntityType} {EntityId} to user {UserId}.",
            permissionId, entityType, entityId, userId);
        return true;
    }

    public async Task<bool> RevokeEntityPermissionFromUserAsync(Guid userId, Guid permissionId, Guid entityId,
        string entityType)
    {
        var existing = await _context.UserEntityPermissions.FirstOrDefaultAsync(uep =>
            uep.UserId == userId &&
            uep.PermissionId == permissionId &&
            uep.EntityId == entityId &&
            uep.EntityType == entityType);
        if (existing is null)
            return false;

        _context.UserEntityPermissions.Remove(existing);
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Revoked permission {PermissionId} on {EntityType} {EntityId} from user {UserId}.",
            permissionId, entityType, entityId, userId);
        return true;
    }

    public async Task<bool> GrantEntityPermissionsToUserAsync(Guid userId, List<PermissionType> permissionTypes,
        Guid entityId, string entityType)
    {
        var permissionNames = permissionTypes.Select(p => p.Name).ToList();
        var permissions = await _context.Permissions
            .Where(p => permissionNames.Contains(p.Name))
            .ToListAsync();

        var existingIds = await _context.UserEntityPermissions
            .Where(uep =>
                uep.UserId == userId &&
                uep.EntityId == entityId &&
                uep.EntityType == entityType)
            .Select(uep => uep.PermissionId)
            .ToListAsync();

        var added = 0;
        foreach (var permission in permissions)
        {
            if (existingIds.Contains(permission.Id))
                continue;

            _context.UserEntityPermissions.Add(new UserEntityPermission
            {
                UserId = userId,
                PermissionId = permission.Id,
                EntityId = entityId,
                EntityType = entityType
            });
            added++;
        }

        if (added == 0)
            return false;

        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Granted {Count} permissions on {EntityType} {EntityId} to user {UserId}.",
            added, entityType, entityId, userId);
        return true;
    }

    public async Task<bool> GrantEntityPermissionsToRoleAsync(Guid roleId, List<PermissionType> permissionTypes,
        Guid entityId, string entityType)
    {
        var permissionNames = permissionTypes.Select(p => p.Name).ToList();
        var permissions = await _context.Permissions
            .Where(p => permissionNames.Contains(p.Name))
            .ToListAsync();

        var existingIds = await _context.RoleEntityPermissions
            .Where(rep =>
                rep.RoleId == roleId &&
                rep.EntityId == entityId &&
                rep.EntityType == entityType)
            .Select(rep => rep.PermissionId)
            .ToListAsync();

        var added = 0;
        foreach (var permission in permissions)
        {
            if (existingIds.Contains(permission.Id))
                continue;

            _context.RoleEntityPermissions.Add(new RoleEntityPermission
            {
                RoleId = roleId,
                PermissionId = permission.Id,
                EntityId = entityId,
                EntityType = entityType
            });
            added++;
        }

        if (added == 0)
            return false;

        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Granted {Count} permissions on {EntityType} {EntityId} to role {RoleId}.",
            added, entityType, entityId, roleId);
        return true;
    }
}
