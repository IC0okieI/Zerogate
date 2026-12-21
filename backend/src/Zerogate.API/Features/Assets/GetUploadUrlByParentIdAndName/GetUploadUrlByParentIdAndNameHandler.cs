using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.GetUploadUrlByParentIdAndName;

public class GetUploadUrlByParentIdAndNameHandler : IRequestHandler<GetUploadUrlByParentIdAndNameCommand, Result<string>>
{
    private readonly ILogger<GetUploadUrlByParentIdAndNameHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IS3Service _s3Service;

    public GetUploadUrlByParentIdAndNameHandler(
        ILogger<GetUploadUrlByParentIdAndNameHandler> logger,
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

    public async ValueTask<Result<string>> Handle(GetUploadUrlByParentIdAndNameCommand request, CancellationToken cancellationToken)
    {
        bool hasPermission = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Asset.CreateAssets,
            request.ProjectId,
            EntityTypeNames.Project
        );
        if (!hasPermission)
        {
            _logger.LogWarning("User {UserId} does not have permission to edit assets in project {ProjectId}.", _userContext.UserId, request.ProjectId);
            return Result<string>.Failure(DefaultErrors.Forbidden);
        }

        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name) ||
            name.Length > 512 ||
            name.Contains('/') ||
            name.Contains('\\') ||
            name == "." ||
            name == "..")
        {
            _logger.LogWarning("Invalid asset name '{Name}' in project {ProjectId}.", request.Name, request.ProjectId);
            return Result<string>.Failure(DefaultErrors.BadRequest);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<string>.Failure(DefaultErrors.NotFound);
        }

        string? parentPath = null;
        if (request.ParentFolderId.HasValue)
        {
            var parent = await _assetRepository.GetAssetByIdAsync(request.ProjectId, request.ParentFolderId.Value);
            if (parent is null)
            {
                _logger.LogWarning("Parent folder {ParentFolderId} not found in project {ProjectId}.", request.ParentFolderId, request.ProjectId);
                return Result<string>.Failure(DefaultErrors.NotFound);
            }

            if (!parent.IsDirectory)
            {
                _logger.LogWarning("Asset {ParentFolderId} in project {ProjectId} is not a folder.", request.ParentFolderId, request.ProjectId);
                return Result<string>.Failure(DefaultErrors.BadRequest);
            }

            parentPath = await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, request.ParentFolderId.Value);
            if (parentPath is null)
            {
                _logger.LogWarning("Path for parent folder {ParentFolderId} not found in project {ProjectId}.", request.ParentFolderId, request.ProjectId);
                return Result<string>.Failure(DefaultErrors.NotFound);
            }
        }

        var siblings = request.ParentFolderId.HasValue
            ? await _assetRepository.ListFolderAsync(request.ProjectId, request.ParentFolderId.Value)
            : await _assetRepository.ListRootFolderAsync(request.ProjectId);

        bool duplicateName = siblings.Any(a => string.Equals(a.Name, name, StringComparison.OrdinalIgnoreCase));
        if (duplicateName)
        {
            _logger.LogWarning("Asset {AssetName} already exists in folder {ParentFolderId} of project {ProjectId}.", name, request.ParentFolderId, request.ProjectId);
            return Result<string>.Failure(DefaultErrors.Conflict);
        }

        var assetPath = parentPath is null ? name : $"{parentPath}/{name}";
        var s3Path = $"{project.NameOnDisk}/{assetPath}";
        var url = await _s3Service.GetPresignedUploadUrlAsync(s3Path);
        if (url is null)
        {
            _logger.LogError("Failed to get presigned upload URL for path {Path}.", s3Path);
            return Result<string>.Failure(DefaultErrors.InternalServerError);
        }

        return Result<string>.Ok(url);
    }
}
