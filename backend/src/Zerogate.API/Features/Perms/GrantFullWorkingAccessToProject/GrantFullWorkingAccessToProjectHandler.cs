using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Perms.GrantFullWorkingAccessToProject;

public class GrantFullWorkingAccessToProjectHandler : IRequestHandler<GrantFullWorkingAccessToProjectCommand, Result<object>>
{
    private readonly ILogger<GrantFullWorkingAccessToProjectHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;

    public GrantFullWorkingAccessToProjectHandler(
        ILogger<GrantFullWorkingAccessToProjectHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IPermissionRepository permissionRepository,
        IUserRepository userRepository,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _permissionRepository = permissionRepository;
        _userRepository = userRepository;
        _projectRepository = projectRepository;
    }

    public async ValueTask<Result<object>> Handle(GrantFullWorkingAccessToProjectCommand request, CancellationToken cancellationToken)
    {
        if (request.ProjectId == Guid.Empty || request.UserId == Guid.Empty)
        {
            return Result<object>.Failure(DefaultErrors.BadRequest);
        }

        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.General.EditPermissions
        );
        if (!hasAccess)
        {
            return Result<object>.Failure(DefaultErrors.Forbidden);
        }

        var user = await _userRepository.GetUserByIdAsync(request.UserId);
        if (user is null)
        {
            return Result<object>.Failure(DefaultErrors.NotFound);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            return Result<object>.Failure(DefaultErrors.NotFound);
        }

        // All asset permissions plus Project.ViewProjects, as entity permissions on the project.
        var permissions = Permissions.Asset.All
            .Append(Permissions.Project.ViewProjects)
            .ToList();

        await _permissionRepository.GrantEntityPermissionsToUserAsync(
            request.UserId,
            permissions,
            request.ProjectId,
            EntityTypeNames.Project
        );

        _logger.LogInformation(
            "Granted full working access on project {ProjectId} to user {UserId}.",
            request.ProjectId, request.UserId);

        return Result<object>.Ok(null);
    }
}
