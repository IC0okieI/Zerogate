namespace Zerogate.Data.Entities;

public class RoleEntityPermission : EntityBase
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;

    public Guid EntityId { get; set; }
    public string EntityType { get; set; } = string.Empty;
}
