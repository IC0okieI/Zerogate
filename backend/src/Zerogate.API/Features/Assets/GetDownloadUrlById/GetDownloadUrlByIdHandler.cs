using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.GetDownloadUrlById;

public class GetDownloadUrlByIdHandler : IRequestHandler<GetDownloadUrlByIdCommand, Result<string>>
{
    private readonly ILogger<GetDownloadUrlByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IS3Service _s3Service;

    public GetDownloadUrlByIdHandler(
        ILogger<GetDownloadUrlByIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IAssetRepository assetRepository,
        IProjectRepository projectRepository,
        IS3Service s3Service)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _assetRepository = assetRepository;
        _projectRepository = projectRepository;
        _s3Service = s3Service;
    }

    public async ValueTask<Result<string>> Handle(GetDownloadUrlByIdCommand request, CancellationToken cancellationToken)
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
            return Result<string>.Failure(DefaultErrors.Forbidden);
        }

        var asset = await _assetRepository.GetAssetByIdAsync(request.ProjectId, request.AssetId);
        if (asset is null)
        {
            _logger.LogWarning("Asset {AssetId} not found in project {ProjectId}.", request.AssetId, request.ProjectId);
            return Result<string>.Failure(DefaultErrors.NotFound);
        }

        if (asset.IsDirectory)
        {
            _logger.LogWarning("Asset {AssetId} in project {ProjectId} is a directory and has no download URL.", request.AssetId, request.ProjectId);
            return Result<string>.Failure(DefaultErrors.BadRequest);
        }

        var assetPath = await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, request.AssetId);
        if (assetPath is null)
        {
            _logger.LogWarning("Path for asset {AssetId} not found in project {ProjectId}.", request.AssetId, request.ProjectId);
            return Result<string>.Failure(DefaultErrors.NotFound);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<string>.Failure(DefaultErrors.NotFound);
        }

        var s3Path = $"{project.NameOnDisk}/{assetPath}";
        var url = await _s3Service.GetPresignedDownloadUrlAsync(s3Path);
        if (url is null)
        {
            _logger.LogError("Failed to get presigned download URL for asset {AssetId} at path {Path}.", request.AssetId, s3Path);
            return Result<string>.Failure(DefaultErrors.InternalServerError);
        }

        return Result<string>.Ok(url);
    }
}
