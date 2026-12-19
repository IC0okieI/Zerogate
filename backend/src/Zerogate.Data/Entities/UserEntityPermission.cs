namespace Zerogate.Data.Entities;

public class UserEntityPermission : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;

    public Guid EntityId { get; set; }
    public string EntityType { get; set; } = string.Empty;
}
