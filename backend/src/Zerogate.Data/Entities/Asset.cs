using Zerogate.Data.DTOs;

namespace Zerogate.Data.Entities;


public class Asset : EntityBase
{
    public string Name { get; set; } = null!;
    public Guid? ParentId { get; set; }
    public bool IsDirectory { get; set; }
    public string Extension { get; set; } = null!;
    public AssetStatus Status { get; set; }
}