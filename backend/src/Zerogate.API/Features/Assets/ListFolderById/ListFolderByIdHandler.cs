using Mediator;
using Microsoft.AspNetCore.SignalR;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.ListFolderById;

public class ListFolderByIdHandler : IRequestHandler<ListFolderByIdCommand, Result<IEnumerable<AssetDto>>>
{
    private readonly ILogger<ListFolderByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IWebDavService _webDavService;
    private readonly IProjectRepository _projectRepository;
    private readonly IHubContext<GeneralHub> _hubContext;

    public ListFolderByIdHandler(
        ILogger<ListFolderByIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IAssetRepository assetRepository,
        IWebDavService webDavService,
        IProjectRepository projectRepository,
        IHubContext<GeneralHub> hubContext)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _assetRepository = assetRepository;
        _webDavService = webDavService;
        _projectRepository = projectRepository;
        _hubContext = hubContext;
    }

    public async ValueTask<Result<IEnumerable<AssetDto>>> Handle(ListFolderByIdCommand request, CancellationToken cancellationToken)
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

        var assets = await _assetRepository.ListFolderAsync(request.ProjectId, request.FolderId);

        // if the folder has no assets in the database; rescan the directory and return the new list of assets.
        if (assets.Count() == 0)
        {
            var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
            if (project is null)
            {
                _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
                return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.NotFound);
            }

            _logger.LogInformation("No assets found for folder {FolderId} in project {ProjectId}. Initiating rescan.", request.FolderId, request.ProjectId);

            var webDavPath = $"{project.NameOnDisk}/{folderPath}";
            var items = await _webDavService.ListDirectoryAsync(webDavPath);
            _logger.LogInformation("Rescan completed for folder {FolderId} in project {ProjectId}. Found {ItemCount} items.", request.FolderId, request.ProjectId, items.Length);

            foreach (var item in items)
            {
                await _assetRepository.CreateAssetAsync(AssetMapping.FromWebDavItem(item, request.ProjectId, request.FolderId));
            }

            assets = await _assetRepository.ListFolderAsync(request.ProjectId, request.FolderId);

            await _hubContext.Clients.All.SendAsync(GeneralHub.AssetBatchAddedChannelUrl, assets,  cancellationToken);
            _logger.LogInformation("Broadcasted {AssetCount} new assets to clients for project {ProjectId}.", assets.Count(), request.ProjectId);
        }

        return Result<IEnumerable<AssetDto>>.Ok(assets);
    }
}
