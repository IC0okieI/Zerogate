namespace Zerogate.Data.Entities;


public class Project : EntityBase
{
    public string Name { get; set; } = null!;
    public string BasePath { get; set; } = null!;

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}