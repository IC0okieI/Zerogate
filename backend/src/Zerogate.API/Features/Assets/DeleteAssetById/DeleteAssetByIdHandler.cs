using Mediator;
using Microsoft.AspNetCore.SignalR;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.DeleteAssetById;

public class DeleteAssetByIdHandler : IRequestHandler<DeleteAssetByIdCommand, Result<AssetDto>>
{
    private readonly ILogger<DeleteAssetByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IWebDavService _webDavService;
    private readonly IHubContext<GeneralHub> _hubContext;

    public DeleteAssetByIdHandler(
        ILogger<DeleteAssetByIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IAssetRepository assetRepository,
        IProjectRepository projectRepository,
        IWebDavService webDavService,
        IHubContext<GeneralHub> hubContext)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _assetRepository = assetRepository;
        _projectRepository = projectRepository;
        _webDavService = webDavService;
        _hubContext = hubContext;
    }

    public async ValueTask<Result<AssetDto>> Handle(DeleteAssetByIdCommand request, CancellationToken cancellationToken)
    {
        bool hasPermission = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Asset.DeleteAssets,
            request.ProjectId,
            EntityTypeNames.Project
        );
        if (!hasPermission)
        {
            _logger.LogWarning("User {UserId} does not have permission to delete assets in project {ProjectId}.", _userContext.UserId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.Forbidden);
        }

        var asset = await _assetRepository.GetAssetByIdAsync(request.ProjectId, request.AssetId);
        if (asset is null)
        {
            _logger.LogWarning("Asset {AssetId} not found in project {ProjectId}.", request.AssetId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        var assetPath = await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, request.AssetId);
        if (assetPath is null)
        {
            _logger.LogWarning("Path for asset {AssetId} not found in project {ProjectId}.", request.AssetId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        // Delete on disk first. If this fails, keep the database row.
        var webDavPath = $"/{project.NameOnDisk}/{assetPath}";        
        bool deletedOnDisk = await _webDavService.DeleteEntityAsync(webDavPath, asset.IsDirectory);
        if (!deletedOnDisk)
        {
            _logger.LogError("Failed to delete asset {AssetId} at path {Path} on WebDAV.", request.AssetId, webDavPath);
            return Result<AssetDto>.Failure(DefaultErrors.InternalServerError);
        }

        bool deleted = await _assetRepository.DeleteAssetAsync(request.ProjectId, request.AssetId);
        if (!deleted)
        {
            _logger.LogWarning("Asset {AssetId} not found in project {ProjectId} for delete.", request.AssetId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        await _hubContext.Clients.All.SendAsync(GeneralHub.AssetRemoveChannelUrl, asset, cancellationToken);
        _logger.LogInformation("Deleted asset {AssetId} in project {ProjectId} and broadcast the removal.", request.AssetId, request.ProjectId);

        return Result<AssetDto>.Ok(asset);
    }
}
