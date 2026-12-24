using Zerogate.Data.Entities;
using Zerogate.Data.Perms;

namespace Zerogate.Data.Interfaces;

public interface IPermissionRepository
{
    // getter
    Task<Permission?> GetPermissionByTypeAsync(PermissionType permissionType);
    Task<List<Permission>> GetAllPermissionsAsync();
    Task<List<RolePermission>> GetAllRolePermissionsAsync(Guid roleId);
    Task<List<UserPermission>> GetAllUserPermissionsAsync(Guid userId);
    Task<List<RoleEntityPermission>> GetAllRoleEntityPermissionsAsync(Guid roleId);
    Task<List<UserEntityPermission>> GetAllUserEntityPermissionsAsync(Guid userId);
    Task<List<Permission>> GetPermissionsByUserIdAsync(Guid userId);
    Task<List<Permission>> GetPermissionsByRoleIdAsync(Guid roleId);
    Task<List<Permission>> GetUserPermissionsByUserIdAsync(Guid userId);
    Task<List<RoleEntityPermission>> GetRoleEntityPermissionsByRoleIdAsync(Guid roleId);
    Task<List<UserEntityPermission>> GetUserEntityPermissionsByUserIdAsync(Guid userId);
    Task<List<Guid>> GetRoleIdsByUserIdAsync(Guid userId);

    // setter
    Task SetUserPermissionAsync(Guid userId, string permissionName, bool isSet);
    Task SetRolePermissionAsync(Guid roleId, string permissionName, bool isSet);
    Task SetRoleEntityPermissionAsync(Guid roleId, string permissionName, Guid entityId, string entityType, bool isSet);
    Task SetUserEntityPermissionAsync(Guid userId, string permissionName, Guid entityId, string entityType, bool isSet);
    Task<bool> GrantPermissionToUserAsync(Guid userId, Guid permissionId);
    Task<bool> RevokePermissionFromUserAsync(Guid userId, Guid permissionId);
    Task<bool> GrantPermissionToRoleAsync(Guid roleId, Guid permissionId);
    Task<bool> RevokePermissionFromRoleAsync(Guid roleId, Guid permissionId);
    Task<bool> GrantEntityPermissionToRoleAsync(Guid roleId, Guid permissionId, Guid entityId, string entityType);
    Task<bool> RevokeEntityPermissionFromRoleAsync(Guid roleId, Guid permissionId, Guid entityId, string entityType);
    Task<bool> GrantEntityPermissionToUserAsync(Guid userId, Guid permissionId, Guid entityId, string entityType);
    Task<bool> RevokeEntityPermissionFromUserAsync(Guid userId, Guid permissionId, Guid entityId, string entityType);

    Task<bool> GrantEntityPermissionsToUserAsync(Guid userId, List<PermissionType> permissions, Guid entityId, string entityType);
    Task<bool> GrantEntityPermissionsToRoleAsync(Guid roleId, List<PermissionType> permissions, Guid entityId, string entityType);
}
