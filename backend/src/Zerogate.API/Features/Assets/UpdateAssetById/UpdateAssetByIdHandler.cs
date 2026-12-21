using Mediator;
using Microsoft.AspNetCore.SignalR;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.UpdateAssetById;

public class UpdateAssetByIdHandler : IRequestHandler<UpdateAssetByIdCommand, Result<AssetDto>>
{
    private readonly ILogger<UpdateAssetByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IHubContext<GeneralHub> _hubContext;
    private readonly IWebDavService _webDavService;

    public UpdateAssetByIdHandler(
        ILogger<UpdateAssetByIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IAssetRepository assetRepository,
        IHubContext<GeneralHub> hubContext,
        IWebDavService webDavService)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _assetRepository = assetRepository;
        _hubContext = hubContext;
        _webDavService = webDavService;
    }

    public async ValueTask<Result<AssetDto>> Handle(UpdateAssetByIdCommand request, CancellationToken cancellationToken)
    {
        bool hasPermission = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Asset.EditAssets,
            request.ProjectId,
            EntityTypeNames.Project
        );
        if (!hasPermission)
        {
            _logger.LogWarning("User {UserId} does not have permission to edit assets in project {ProjectId}.", _userContext.UserId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.Forbidden);
        }

        var asset = await _assetRepository.GetAssetByIdAsync(request.ProjectId, request.AssetId);
        if (asset is null)
        {
            _logger.LogWarning("Asset {AssetId} not found in project {ProjectId}.", request.AssetId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        // name validation and uniqueness check
        if (request.Name is not null && request.Name != asset.Name)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 512)
            {
                return Result<AssetDto>.Failure(DefaultErrors.BadRequest);
            }

            var siblings = asset.ParentId.HasValue
                ? await _assetRepository.ListFolderAsync(request.ProjectId, asset.ParentId.Value)
                : await _assetRepository.ListRootFolderAsync(request.ProjectId);

            bool duplicateName = siblings.Any(a =>
                a.Id != request.AssetId &&
                string.Equals(a.Name, request.Name, StringComparison.OrdinalIgnoreCase));
            if (duplicateName)
            {
                return Result<AssetDto>.Failure(DefaultErrors.Conflict);
            }

            asset.Name = request.Name;

            string? sourcePath = await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, request.AssetId);
            if (sourcePath is null)
            {
                _logger.LogError("Failed to retrieve the full path for asset {AssetId} in project {ProjectId}.", request.AssetId, request.ProjectId);
                return Result<AssetDto>.Failure(DefaultErrors.InternalServerError);
            }
            string destinationPath = asset.ParentId.HasValue
                ? await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, asset.ParentId.Value) + "/" + request.Name
                : request.Name;

            bool moveResult = await _webDavService.MoveEntityAsync(
                sourcePath,
                destinationPath,
                asset.IsDirectory
            );
            if (!moveResult)
            {
                _logger.LogError("Failed to move asset {AssetId} from {SourcePath} to {DestinationPath}.", request.AssetId, sourcePath, destinationPath);
                return Result<AssetDto>.Failure(DefaultErrors.InternalServerError);
            }
        }

        if (request.Status.HasValue && request.Status != asset.Status)
        {
            asset.Status = request.Status.Value;
            asset.StatusChangedAt = DateTime.UtcNow;
        }

        var updated = await _assetRepository.UpdateAssetAsync(asset);
        if (updated is null)
        {
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        await _hubContext.Clients.All.SendAsync(GeneralHub.AssetUpdateChannelUrl, updated, cancellationToken);
        _logger.LogInformation("Updated asset {AssetId} in project {ProjectId} and broadcast the update.", request.AssetId, request.ProjectId);

        return Result<AssetDto>.Ok(updated);
    }
}
