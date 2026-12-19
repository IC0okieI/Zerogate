namespace Zerogate.Data.Permissions;

public class GeneralPermissions
{
    public PermissionType ViewPermissions { get; } = new PermissionType("General.ViewPermissions", "View permissions of roles");
    public PermissionType EditPermissions { get; } = new PermissionType("General.EditPermissions", "Edit permissions of roles");

    public PermissionType[] All =>
        [ViewPermissions, EditPermissions];
}
