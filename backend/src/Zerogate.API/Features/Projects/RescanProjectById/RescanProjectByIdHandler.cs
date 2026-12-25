using Mediator;
using WebDAVClient.Model;
using Zerogate.API.Extensions;
using Zerogate.API.Features.Assets;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.RescanProjectById;

public class RescanProjectByIdHandler : IRequestHandler<RescanProjectByIdCommand, Result<IEnumerable<AssetDto>>>
{
    private readonly ILogger<RescanProjectByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IWebDavService _webDavService;
    private readonly IProjectRepository _projectRepository;

    private sealed record DiskAsset(string Path, string? ParentPath, int Depth, Item Item);

    public RescanProjectByIdHandler(
        ILogger<RescanProjectByIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IAssetRepository assetRepository,
        IWebDavService webDavService,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _assetRepository = assetRepository;
        _webDavService = webDavService;
        _projectRepository = projectRepository;
    }

    public async ValueTask<Result<IEnumerable<AssetDto>>> Handle(RescanProjectByIdCommand request, CancellationToken cancellationToken)
    {
        bool hasPermission = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Asset.CreateAssets,
            request.ProjectId,
            EntityTypeNames.Project
        );
        if (!hasPermission)
        {
            _logger.LogWarning("User {UserId} does not have global permission to edit projects.", _userContext.UserId);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.Forbidden);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.NotFound);
        }

        // Guard: do not remove database rows when the project folder cannot be reached on disk.
        var rootItem = await _webDavService.EntityExistsAsync(project.NameOnDisk);
        if (rootItem is null)
        {
            _logger.LogError("Project folder {RootPath} does not exist on disk or WebDAV is unavailable.", project.NameOnDisk);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.InternalServerError);
        }

        var diskAssets = new List<DiskAsset>();
        await CollectDiskAssetsAsync(project.NameOnDisk, null, 0, diskAssets, cancellationToken);

        var dbAssets = (await _assetRepository.GetAllAssetsByProjectId(request.ProjectId)).ToList();
        var dbById = new Dictionary<Guid, AssetDto>();
        foreach (var asset in dbAssets)
        {
            dbById[asset.Id] = asset;
        }

        var diskPaths = new HashSet<string>(diskAssets.Select(d => d.Path), StringComparer.Ordinal);

        // Compute the path of each database asset and map path -> id.
        var dbPathById = new Dictionary<Guid, string>();
        var diskPathToId = new Dictionary<string, Guid>(StringComparer.Ordinal);
        foreach (var asset in dbAssets)
        {
            var path = BuildPath(asset, dbById);
            if (path is null) continue;
            dbPathById[asset.Id] = path;
            diskPathToId.TryAdd(path, asset.Id);
        }

        // Remove assets that are in the database but not on the disk. Delete children first.
        var toDelete = dbAssets
            .Where(a => dbPathById.TryGetValue(a.Id, out var path) && !diskPaths.Contains(path))
            .OrderByDescending(a => DepthOf(dbPathById[a.Id]))
            .ToList();
        foreach (var asset in toDelete)
        {
            await _assetRepository.DeleteAssetAsync(request.ProjectId, asset.Id);
        }

        // Add assets that are on the disk but not in the database. Add parents first.
        var toAdd = diskAssets
            .Where(d => !diskPathToId.ContainsKey(d.Path))
            .OrderBy(d => d.Depth)
            .ToList();
        foreach (var diskAsset in toAdd)
        {
            Guid? parentId = null;
            if (diskAsset.ParentPath is not null)
            {
                if (!diskPathToId.TryGetValue(diskAsset.ParentPath, out var foundParentId))
                {
                    _logger.LogWarning("Parent path {ParentPath} not found for disk asset {Path} in project {ProjectId}.", diskAsset.ParentPath, diskAsset.Path, request.ProjectId);
                    continue;
                }
                parentId = foundParentId;
            }

            var created = await _assetRepository.CreateAssetAsync(
                AssetMapping.FromWebDavItem(diskAsset.Item, request.ProjectId, parentId));
            diskPathToId[diskAsset.Path] = created.Id;
        }

        var assets = await _assetRepository.GetAllAssetsByProjectId(request.ProjectId);
        _logger.LogInformation(
            "Rescanned project {ProjectId}. Disk items: {DiskCount}, removed: {RemovedCount}, added: {AddedCount}, database items: {DbCount}.",
            request.ProjectId, diskAssets.Count, toDelete.Count, toAdd.Count, assets.Count());

        return Result<IEnumerable<AssetDto>>.Ok(assets);
    }

    private async Task CollectDiskAssetsAsync(
        string webDavPath,
        string? currentPath,
        int depth,
        List<DiskAsset> result,
        CancellationToken cancellationToken)
    {
        var items = await _webDavService.ListDirectoryAsync(webDavPath);
        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var path = currentPath is null ? item.DisplayName : $"{currentPath}/{item.DisplayName}";
            result.Add(new DiskAsset(path, currentPath, depth, item));

            if (item.IsCollection)
            {
                var childWebDavPath = $"{webDavPath}/{item.DisplayName}";
                await CollectDiskAssetsAsync(childWebDavPath, path, depth + 1, result, cancellationToken);
            }
        }
    }

    private static string? BuildPath(AssetDto asset, Dictionary<Guid, AssetDto> dbById)
    {
        var segments = new List<string>();
        var seen = new HashSet<Guid>();
        AssetDto? current = asset;

        while (current is not null)
        {
            if (!seen.Add(current.Id)) return null;
            segments.Add(current.Name);
            current = current.ParentId.HasValue && dbById.TryGetValue(current.ParentId.Value, out var parent)
                ? parent
                : null;
        }

        segments.Reverse();
        return string.Join("/", segments);
    }

    private static int DepthOf(string path) => path.Count(c => c == '/') + 1;
}
