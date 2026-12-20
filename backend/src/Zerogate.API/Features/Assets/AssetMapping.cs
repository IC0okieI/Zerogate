using WebDAVClient.Model;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets;

public static class AssetMapping
{
    public static AssetDto FromWebDavItem(Item item, Guid projectId, Guid? parentId)
    {
        var extension = item.IsCollection ? string.Empty : Path.GetExtension(item.DisplayName);

        return new AssetDto
        {
            Name = item.DisplayName,
            ParentId = parentId,
            IsDirectory = item.IsCollection,
            Extension = extension,
            Status = AssetStatus.New,
            StatusChangedAt = DateTime.UtcNow,
            MimeType = item.IsCollection ? MimeType.Folder : MimeTypeExtensions.FromExtension(extension),
            ProjectId = projectId,
        };
    }
}
