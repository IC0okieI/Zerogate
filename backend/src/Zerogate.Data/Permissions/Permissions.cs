namespace Zerogate.Data.Permissions;

/// <summary>
/// Provides access to the application's permission definitions, grouped by feature.
/// </summary>
public static class Permissions
{
    /// <summary>
    /// Contains general permissions shared across the application.
    /// </summary>
    public static readonly GeneralPermissions General = new GeneralPermissions();

    /// <summary>
    /// Contains permissions for managing user accounts.
    /// </summary>
    public static readonly UserManagementPermissions UserManagement = new UserManagementPermissions();

    /// <summary>
    /// Collects the permission definitions from all registered permission groups.
    /// </summary>
    /// <returns>A new array containing all permissions of the application.</returns>
    public static PermissionType[] AllPermissions()
    {
        List<PermissionType> allPermissions = new List<PermissionType>();
        allPermissions.AddRange(General.All);
        allPermissions.AddRange(UserManagement.All);
        return allPermissions.ToArray();
    }
}
