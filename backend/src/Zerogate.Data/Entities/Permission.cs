namespace Zerogate.Data.Entities;

public class Permission : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
