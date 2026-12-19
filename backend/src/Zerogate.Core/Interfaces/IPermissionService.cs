using Zerogate.Data.Permissions;

namespace Zerogate.Core.Interfaces;

public interface IPermissionService
{
    Task<bool> HasPermissionAsync(Guid userId, PermissionType permission);
    Task<bool> HasPermissionAsync(Guid userId, PermissionType permission, Guid entityId, string entityType);

    Task<bool> HasAnyEntityPermissionAsync(Guid userId, PermissionType permission, string entityType);
}
