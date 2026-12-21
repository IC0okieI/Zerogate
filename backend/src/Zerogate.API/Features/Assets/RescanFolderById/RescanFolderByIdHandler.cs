using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.RescanFolderById;

public class RescanFolderByIdHandler : IRequestHandler<RescanFolderByIdCommand, Result<IEnumerable<AssetDto>>>
{
    private readonly ILogger<RescanFolderByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IWebDavService _webDavService;
    private readonly IProjectRepository _projectRepository;

    public RescanFolderByIdHandler(
        ILogger<RescanFolderByIdHandler> logger,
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

    public async ValueTask<Result<IEnumerable<AssetDto>>> Handle(RescanFolderByIdCommand request, CancellationToken cancellationToken)
    {
        bool hasPermission = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Asset.ViewAssets,
            request.ProjectId,
            EntityTypeNames.Project
        );
        if (!hasPermission)
        {
            _logger.LogWarning("User {UserId} does not have permission to view assets in project {ProjectId}.", _userContext.UserId, request.ProjectId);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.Forbidden);
        }

        var folderPath = await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, request.FolderId);
        if (folderPath is null)
        {
            _logger.LogWarning("Folder {FolderId} not found in project {ProjectId}.", request.FolderId, request.ProjectId);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.NotFound);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.NotFound);
        }

        var webDavPath = $"{project.NameOnDisk}/{folderPath}";
        _logger.LogInformation("Rescanning folder with webdav path {WebDavPath} in project {ProjectId}.", webDavPath, request.ProjectId);
        var items = await _webDavService.ListDirectoryAsync(webDavPath);
        var assets = await _assetRepository.ListFolderAsync(request.ProjectId, request.FolderId);

        var diskNames = items.Select(i => i.DisplayName).ToHashSet(StringComparer.Ordinal);
        var dbNames = assets.Select(a => a.Name).ToHashSet(StringComparer.Ordinal);

        // Remove assets that are in the database but not on the disk.
        foreach (var asset in assets.Where(a => !diskNames.Contains(a.Name)))
        {
            await _assetRepository.DeleteAssetAsync(request.ProjectId, asset.Id);
        }

        // Add assets that are on the disk but not in the database.
        foreach (var item in items.Where(i => !dbNames.Contains(i.DisplayName)))
        {
            await _assetRepository.CreateAssetAsync(AssetMapping.FromWebDavItem(item, request.ProjectId, request.FolderId));
        }

        assets = await _assetRepository.ListFolderAsync(request.ProjectId, request.FolderId);
        _logger.LogInformation(
            "Rescanned folder {FolderId} in project {ProjectId}. Disk items: {DiskCount}, database items: {DbCount}.",
            request.FolderId, request.ProjectId, items.Length, assets.Count());

        return Result<IEnumerable<AssetDto>>.Ok(assets);
    }
}
