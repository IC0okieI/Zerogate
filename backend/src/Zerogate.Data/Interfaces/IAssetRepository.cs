using Zerogate.Data.DTOs;

namespace Zerogate.Data.Interfaces;

public interface IAssetRepository
{
    // Create
    Task<AssetDto> CreateAssetAsync(AssetDto asset);

    // Read
    Task<IEnumerable<AssetDto>> ListRootFolderAsync(Guid projectId);
    Task<IEnumerable<AssetDto>> ListFolderAsync(Guid projectId, Guid folderId);
    Task<IEnumerable<AssetDto>> GetAllAssetsByProjectId(Guid projectId);
    Task<string?> GetFullAssetPathByIdAsync(Guid projectId, Guid assetId);
    Task<AssetDto?> GetAssetByIdAsync(Guid projectId, Guid assetId);

    // Update
    Task<AssetDto?> UpdateAssetAsync(AssetDto asset);

    // Delete
    Task<bool> DeleteAssetAsync(Guid projectId, Guid assetId);
}