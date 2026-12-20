using Zerogate.Data.DTOs;

namespace Zerogate.Data.Entities;


public class Asset : EntityBase
{
    public string Name { get; set; } = null!;
    public Guid? ParentId { get; set; }
    public bool IsDirectory { get; set; }
    public string Extension { get; set; } = string.Empty;
    public AssetStatus Status { get; set; }
    public DateTime StatusChangedAt { get; set; }
    public MimeType MimeType { get; set; } = MimeType.Unknown;

    public Guid ProjectId { get; set; }
    public virtual Project Project { get; set; } = null!;


    public AssetDto ToDto()
    {
        return new AssetDto
        {
            Id = this.Id,
            Name = this.Name,
            ParentId = this.ParentId,
            IsDirectory = this.IsDirectory,
            Extension = this.Extension,
            Status = this.Status,
            StatusChangedAt = this.StatusChangedAt,
            MimeType = this.MimeType,
            ProjectId = this.ProjectId
        };
    }
}


public static class AssetExtensions
{
    public static IEnumerable<AssetDto> ToDtoList(this IEnumerable<Asset> assets)
    {
        return assets.Select(a => a.ToDto());
    }
}