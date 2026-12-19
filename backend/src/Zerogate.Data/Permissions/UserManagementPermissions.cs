namespace Zerogate.Data.Permissions;

/// <summary>
/// Defines permissions for managing any other registered user account.
/// </summary>
public sealed class UserManagementPermissions
{
    /// <summary>Gets the permission to create administrator accounts.</summary>
    public PermissionType CreateAdminPermission { get; } = new("User.CreateAdminPermission",
        "Allows creating administrator accounts.");

    /// <summary> Gets the permission to create user accounts.</summary>
    public PermissionType CreateUserPermission { get; } = new("User.CreateUserPermission",
        "Allows creating user accounts.");

    /// <summary>
    /// Gets the permission to update any other registered user account.
    /// </summary>
    public PermissionType UpdatePermission { get; } = new PermissionType("User.UpdatePermission",
        "Allows updating the account information of any other registered user.");

    /// <summary>
    /// Gets the permission to delete any other registered user account.
    /// </summary>
    public PermissionType DeletePermission { get; } = new PermissionType("User.DeletePermission",
        "Allows deleting the account of any other registered user.");

    /// <summary>
    /// Gets a new array containing all user management permission definitions.
    /// </summary>
    public PermissionType[] All => [
        CreateAdminPermission,
        CreateUserPermission,
        UpdatePermission,
        DeletePermission
    ];
}
