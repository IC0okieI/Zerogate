using Mediator;
using Microsoft.AspNetCore.SignalR;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Assets.CreateAsset;

public class CreateAssetHandler : IRequestHandler<CreateAssetCommand, Result<AssetDto>>
{
    private readonly ILogger<CreateAssetHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IAssetRepository _assetRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IWebDavService _webDavService;
    private readonly IHubContext<GeneralHub> _hubContext;

    public CreateAssetHandler(
        ILogger<CreateAssetHandler> logger,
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

    public async ValueTask<Result<AssetDto>> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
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
            return Result<AssetDto>.Failure(DefaultErrors.Forbidden);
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
            return Result<AssetDto>.Failure(DefaultErrors.BadRequest);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} not found.", request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.NotFound);
        }

        string? parentPath = null;
        if (request.ParentFolderId.HasValue)
        {
            var parent = await _assetRepository.GetAssetByIdAsync(request.ProjectId, request.ParentFolderId.Value);
            if (parent is null)
            {
                _logger.LogWarning("Parent folder {ParentFolderId} not found in project {ProjectId}.", request.ParentFolderId, request.ProjectId);
                return Result<AssetDto>.Failure(DefaultErrors.NotFound);
            }

            if (!parent.IsDirectory)
            {
                _logger.LogWarning("Asset {ParentFolderId} in project {ProjectId} is not a folder.", request.ParentFolderId, request.ProjectId);
                return Result<AssetDto>.Failure(DefaultErrors.BadRequest);
            }

            parentPath = await _assetRepository.GetFullAssetPathByIdAsync(request.ProjectId, request.ParentFolderId.Value);
            if (parentPath is null)
            {
                _logger.LogWarning("Path for parent folder {ParentFolderId} not found in project {ProjectId}.", request.ParentFolderId, request.ProjectId);
                return Result<AssetDto>.Failure(DefaultErrors.NotFound);
            }
        }

        var siblings = request.ParentFolderId.HasValue
            ? await _assetRepository.ListFolderAsync(request.ProjectId, request.ParentFolderId.Value)
            : await _assetRepository.ListRootFolderAsync(request.ProjectId);

        bool duplicateName = siblings.Any(a => string.Equals(a.Name, name, StringComparison.OrdinalIgnoreCase));
        if (duplicateName)
        {
            _logger.LogWarning("Asset {AssetName} already exists in folder {ParentFolderId} of project {ProjectId}.", name, request.ParentFolderId, request.ProjectId);
            return Result<AssetDto>.Failure(DefaultErrors.Conflict);
        }

        var parentDirPath = string.Empty;
        if (parentPath == null || parentPath == string.Empty)
        {
            parentDirPath = project.NameOnDisk;
        }
        else
        {
            parentDirPath = $"{project.NameOnDisk}/{parentPath}";
        }

        if (request.IsFolder)
        {
            try
            {
                var createdFolder = await _webDavService.CreateDirectoryAsync(parentDirPath, name);
                if (createdFolder is null)
                {
                    _logger.LogError("Failed to create folder {Name} in path {Path}.", name, parentDirPath);
                    return Result<AssetDto>.Failure(DefaultErrors.InternalServerError);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating folder {Name} in path {Path}.", name, parentDirPath);
                return Result<AssetDto>.Failure(DefaultErrors.InternalServerError);
            }
        }
        else
        {
            var webDavPath = $"{parentDirPath}/{name}";
            int tries_left = 10;
            while (tries_left > 0)
            {
                var item = await _webDavService.EntityExistsAsync(webDavPath);
                if (item is not null)
                {
                    _logger.LogInformation("Uploaded asset {Name} found in folder {FolderPath}.", name, webDavPath);
                    break;
                }

                tries_left--;
                if (tries_left == 0)
                {
                    _logger.LogWarning(
                        "Uploaded asset {Name} not found in folder {FolderPath} after multiple attempts.",
                        name, webDavPath);
                    return Result<AssetDto>.Failure(DefaultErrors.NotFound);
                }

                _logger.LogInformation("Uploaded asset {Name} not found in folder {FolderPath}. Retrying in 1 second...", name, webDavPath);
                await Task.Delay(2000);
            }
        }

        var extension = request.IsFolder ? string.Empty : Path.GetExtension(name);
        var assetDto = new AssetDto
        {
            Name = name,
            ParentId = request.ParentFolderId,
            IsDirectory = request.IsFolder,
            Extension = extension,
            Status = AssetStatus.New,
            StatusChangedAt = DateTime.UtcNow,
            MimeType = request.IsFolder ? MimeType.Folder : MimeTypeExtensions.FromExtension(extension),
            ProjectId = request.ProjectId
        };

        var created = await _assetRepository.CreateAssetAsync(assetDto);
        await _hubContext.Clients.All.SendAsync(GeneralHub.AssetAddedChannelUrl, created, cancellationToken);
        _logger.LogInformation("Created asset {AssetId} ({Name}) in project {ProjectId} and broadcast the add.", created.Id, created.Name, request.ProjectId);

        return Result<AssetDto>.Ok(created);
    }
}
