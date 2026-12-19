using Zerogate.Core.Interfaces;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Permissions;

namespace Zerogate.Core.Services;

/// <summary>
/// Service responsible for checking user permissions based on roles and direct assignments.
/// </summary>
public class PermissionService : IPermissionService
{
    private readonly IPermissionRepository _permissionRepository;

    public PermissionService(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    /// <summary>
    /// Checks if a user has a specific permission.
    /// </summary>
    public async Task<bool> HasPermissionAsync(Guid userId, PermissionType permission)
    {
        var permissions = await _permissionRepository.GetPermissionsByUserIdAsync(userId);
        return permissions.Any(p => p.Name == permission.Name);
    }

    /// <summary>
    /// Checks if a user has a specific permission, scoped to a specific entity.
    /// </summary>
    public async Task<bool> HasPermissionAsync(Guid userId, PermissionType permission, Guid entityId, string entityType)
    {
        // 1. Check global permissions from roles and direct assignments.
        if (await HasPermissionAsync(userId, permission))
            return true;

        // Validate entityId and entityType.
        if (entityId == Guid.Empty || string.IsNullOrWhiteSpace(entityType))
            return false;

        // 2. Check if a user role has the entity-specific permission.
        var roleIds = await _permissionRepository.GetRoleIdsByUserIdAsync(userId);
        foreach (var roleId in roleIds)
        {
            var roleEntityPermissions = await _permissionRepository.GetAllRoleEntityPermissionsAsync(roleId);
            if (roleEntityPermissions.Any(rep => rep.Permission.Name == permission.Name &&
                                                rep.EntityId == entityId &&
                                                rep.EntityType == entityType))
            {
                return true;
            }
        }

        // 3. Check if the user has the entity-specific permission directly.
        var userEntityPermissions = await _permissionRepository.GetAllUserEntityPermissionsAsync(userId);
        return userEntityPermissions.Any(uep => uep.Permission.Name == permission.Name &&
                                                uep.EntityId == entityId &&
                                                uep.EntityType == entityType);
    }

    /// <summary>
    /// Checks if a user has a specific permission for any entity of a given type.
    /// </summary>
    public async Task<bool> HasAnyEntityPermissionAsync(Guid userId, PermissionType permission, string entityType)
    {
        if (string.IsNullOrWhiteSpace(entityType))
            return false;

        // 1. Check if a user role has the permission for any entity of this type.
        var roleIds = await _permissionRepository.GetRoleIdsByUserIdAsync(userId);
        foreach (var roleId in roleIds)
        {
            var roleEntityPermissions = await _permissionRepository.GetAllRoleEntityPermissionsAsync(roleId);
            if (roleEntityPermissions.Any(rep => rep.Permission.Name == permission.Name &&
                                                rep.EntityType == entityType))
            {
                return true;
            }
        }

        // 2. Check if the user has the permission for any entity of this type directly.
        var userEntityPermissions = await _permissionRepository.GetAllUserEntityPermissionsAsync(userId);
        return userEntityPermissions.Any(uep => uep.Permission.Name == permission.Name &&
                                                uep.EntityType == entityType);
    }
}
