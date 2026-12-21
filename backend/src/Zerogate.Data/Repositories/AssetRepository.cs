using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Zerogate.Data.DTOs;
using Zerogate.Data.Entities;
using Zerogate.Data.EntityFramework;
using Zerogate.Data.Interfaces;

namespace Zerogate.Data.Repositories;


public class AssetRepository : IAssetRepository
{
    private readonly ILogger<AssetRepository> _logger;
    private readonly ApplicationDbContext _context;

    public AssetRepository(
        ILogger<AssetRepository> logger,
        ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<AssetDto> CreateAssetAsync(AssetDto asset)
    {
        // check if asset already exists
        var existingAsset = await _context.Assets
            .AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.ProjectId == asset.ProjectId &&
                a.ParentId == asset.ParentId &&
                a.Name == asset.Name);
        if (existingAsset != null)
        {
            _logger.LogWarning("Asset {AssetName} already exists in project {ProjectId}.", asset.Name, asset.ProjectId);
            return existingAsset.ToDto();
        }

        Asset entity = new Asset
        {
            Id = Guid.NewGuid(),
            Name = asset.Name,
            ParentId = asset.ParentId,
            IsDirectory = asset.IsDirectory,
            Extension = asset.Extension,
            Status = asset.Status,
            StatusChangedAt = asset.StatusChangedAt,
            MimeType = asset.MimeType,
            ProjectId = asset.ProjectId
        };

        _context.Assets.Add(entity);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Asset {AssetName} created in project {ProjectId}.", asset.Name, asset.ProjectId);

        return entity.ToDto();
    }


    public async Task<IEnumerable<AssetDto>> ListRootFolderAsync(Guid projectId)
    {
        var rootAssets = await _context.Assets
            .AsNoTracking()
            .Where(a => a.ProjectId == projectId && a.ParentId == null)
            .ToListAsync();

        return rootAssets.ToDtoList();
    }

    public async Task<IEnumerable<AssetDto>> GetAllAssetsByProjectId(Guid projectId)
    {
        var assets = await _context.Assets
            .AsNoTracking()
            .Where(a => a.ProjectId == projectId)
            .ToListAsync();

        return assets.ToDtoList();
    }

    public async Task<IEnumerable<AssetDto>> ListFolderAsync(Guid projectId, Guid folderId)
    {
        var folderAssets = await _context.Assets
            .AsNoTracking()
            .Where(a => a.ProjectId == projectId && a.ParentId == folderId)
            .ToListAsync();

        return folderAssets.ToDtoList();
    }

    public async Task<string?> GetFullAssetPathByIdAsync(Guid projectId, Guid assetId)
    {
        var asset = await _context.Assets
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.ProjectId == projectId && a.Id == assetId);

        if (asset == null)
        {
            _logger.LogWarning("Asset with ID {AssetId} not found in project {ProjectId}.", assetId, projectId);
            return null;
        }

        List<string> pathSegments = new List<string>();
        Asset? currentAsset = asset;

        while (currentAsset != null)
        {
            pathSegments.Add(currentAsset.Name);
            if (currentAsset.ParentId.HasValue)
            {
                currentAsset = await _context.Assets
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.ProjectId == projectId && a.Id == currentAsset.ParentId.Value);
            }
            else
            {
                currentAsset = null;
            }
        }

        pathSegments.Reverse();
        return string.Join("/", pathSegments);
    }

    public async Task<AssetDto?> GetAssetByIdAsync(Guid projectId, Guid assetId)
    {
        var asset = await _context.Assets
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.ProjectId == projectId && a.Id == assetId);

        return asset?.ToDto();
    }

    public async Task<AssetDto?> UpdateAssetAsync(AssetDto asset)
    {
        var entity = await _context.Assets
            .FirstOrDefaultAsync(a => a.ProjectId == asset.ProjectId && a.Id == asset.Id);

        if (entity == null)
        {
            _logger.LogWarning("Asset with ID {AssetId} was not found for update in project {ProjectId}.", asset.Id, asset.ProjectId);
            return null;
        }

        entity.Name = asset.Name;
        entity.Status = asset.Status;
        entity.StatusChangedAt = asset.StatusChangedAt;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Asset {AssetId} updated in project {ProjectId}.", asset.Id, asset.ProjectId);
        return entity.ToDto();
    }

    public async Task<bool> DeleteAssetAsync(Guid projectId, Guid assetId)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.ProjectId == projectId && a.Id == assetId);

        if (asset == null)
        {
            _logger.LogWarning("Asset with ID {AssetId} not found in project {ProjectId} for delete.", assetId, projectId);
            return false;
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Asset {AssetId} deleted from project {ProjectId}.", assetId, projectId);
        return true;
    }
}