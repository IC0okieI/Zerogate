namespace Zerogate.Data.DTOs;

public class AssetDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid? ParentId { get; set; }
    public bool IsDirectory { get; set; }
    public string Extension { get; set; } = string.Empty;
    public AssetStatus Status { get; set; }
    public DateTime StatusChangedAt { get; set; }
    public MimeType MimeType { get; set; } = MimeType.Unknown;

    public Guid ProjectId { get; set; }


    // toString
    public override string ToString()
    {
        return $"AssetDto {{ Id = {Id}, Name = {Name}, ParentId = {ParentId}, IsDirectory = {IsDirectory}, Extension = {Extension}, Status = {Status}, StatusChangedAt = {StatusChangedAt}, MimeType = {MimeType} }}";
    }
}