using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.ListRootFolder;

public class ListRootFolderHandler : IRequestHandler<ListRootFolderCommand, Result<IEnumerable<AssetDto>>>
{
    private readonly ILogger<ListRootFolderHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IWebDavService _webDavService;
    private readonly IProjectRepository _projectRepository;

    public ListRootFolderHandler(
        ILogger<ListRootFolderHandler> logger,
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

    public async ValueTask<Result<IEnumerable<AssetDto>>> Handle(ListRootFolderCommand request, CancellationToken cancellationToken)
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

        var assets = await _assetRepository.ListRootFolderAsync(request.ProjectId);

        // if assets have length 0; rescan the directory and return the new list of assets.
        if (assets.Count() == 0)
        {
            _logger.LogInformation("No assets found in the root folder for project {ProjectId}. Initiating rescan.", request.ProjectId);
            
            var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
            if (project == null)
            {
                _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
                return Result<IEnumerable<AssetDto>>.Ok(assets); // Return empty list if project not found
            }

            var items = await _webDavService.ListDirectoryAsync(project.NameOnDisk);
            _logger.LogInformation("Rescan completed for project {ProjectId}. Found {ItemCount} items.", request.ProjectId, items.Count());

            foreach (var item in items)
            {
                await _assetRepository.CreateAssetAsync(AssetMapping.FromWebDavItem(item, request.ProjectId, null));
            }

            assets = await _assetRepository.ListRootFolderAsync(request.ProjectId);
        }

        return Result<IEnumerable<AssetDto>>.Ok(assets);
    }
}
