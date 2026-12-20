using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.CanEditProject;

public class CanEditProjectHandler : IRequestHandler<CanEditProjectCommand, Result<bool>>
{
    private readonly ILogger<CanEditProjectHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;

    public CanEditProjectHandler(
        ILogger<CanEditProjectHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
    }

    public async ValueTask<Result<bool>> Handle(CanEditProjectCommand request, CancellationToken cancellationToken)
    {
        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.EditProjects,
            request.ProjectId,
            EntityTypeNames.Project
        );

        return Result<bool>.Ok(hasAccess);
    }
}
