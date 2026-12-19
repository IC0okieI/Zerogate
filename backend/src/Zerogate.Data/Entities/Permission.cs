using Zerogate.Data.Perms;

namespace Zerogate.Data.Entities;

public class Permission : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;


    public Permission()
    {
    }

    public Permission(PermissionType permission)
    {
        Name = permission.Name;
        Description = permission.Description;
    }
}
