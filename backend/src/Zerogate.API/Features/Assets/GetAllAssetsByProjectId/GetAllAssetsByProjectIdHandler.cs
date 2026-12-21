using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.GetAllAssetsByProjectId;

public class GetAllAssetsByProjectIdHandler : IRequestHandler<GetAllAssetsByProjectIdCommand, Result<IEnumerable<AssetDto>>>
{
    private readonly ILogger<GetAllAssetsByProjectIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IProjectRepository _projectRepository;

    public GetAllAssetsByProjectIdHandler(
        ILogger<GetAllAssetsByProjectIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IAssetRepository assetRepository,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _assetRepository = assetRepository;
        _projectRepository = projectRepository;
    }

    public async ValueTask<Result<IEnumerable<AssetDto>>> Handle(GetAllAssetsByProjectIdCommand request, CancellationToken cancellationToken)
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

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<IEnumerable<AssetDto>>.Failure(DefaultErrors.NotFound);
        }

        var assets = await _assetRepository.GetAllAssetsByProjectId(request.ProjectId);
        _logger.LogInformation("Listed all assets for project {ProjectId}. Count: {Count}.", request.ProjectId, assets.Count());

        // filter out the directories from the assets list
        assets = assets.Where(asset => asset.IsDirectory == false);

        return Result<IEnumerable<AssetDto>>.Ok(assets);
    }
}
