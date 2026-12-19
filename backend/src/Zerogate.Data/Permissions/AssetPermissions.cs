namespace Zerogate.Data.Perms;

public class AssetPermissions
{
    public PermissionType ViewAssets { get; } = new PermissionType("Asset.ViewAssets", "View assets");
    public PermissionType EditAssets { get; } = new PermissionType("Asset.EditAssets", "Edit assets");
    public PermissionType CreateAssets { get; } = new PermissionType("Asset.CreateAssets", "Create assets");
    public PermissionType DeleteAssets { get; } = new PermissionType("Asset.DeleteAssets", "Delete assets");

    public PermissionType[] All =>
        [ViewAssets, EditAssets, CreateAssets, DeleteAssets];
}