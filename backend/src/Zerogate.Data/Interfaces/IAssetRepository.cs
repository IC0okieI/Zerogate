using Zerogate.Data.DTOs;

namespace Zerogate.Data.Interfaces;

public interface IAssetRepository
{
    // Create
    Task<AssetDto> CreateAssetAsync(AssetDto asset);

    // Read
    Task<IEnumerable<AssetDto>> ListRootFolderAsync(Guid projectId);
    Task<IEnumerable<AssetDto>> ListFolderAsync(Guid projectId, Guid folderId);
    Task<string?> GetFullAssetPathByIdAsync(Guid projectId, Guid assetId);

    // Delete
    Task<bool> DeleteAssetAsync(Guid projectId, Guid assetId);
}